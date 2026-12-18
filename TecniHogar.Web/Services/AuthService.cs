using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface IAuthService
{
    Task<ResultadoLogin> IniciarSesionAsync(string correo, string clave);
    ClaimsPrincipal CrearPrincipal(UsuarioAcceso usuario);
    ClaimsPrincipal ActualizarEstado(ClaimsPrincipal actual, EstadoCuenta estado);
    Task<ResultadoOperacion> RegistrarClienteAsync(RegistroClienteVM modelo);
    Task<ResultadoOperacion> RegistrarTecnicoAsync(RegistroTecnicoVM modelo);
    Task<ResultadoOperacion> CambiarClaveAsync(int idUsuario, string correo, string actual, string nueva);
    Task<EstadoCuenta?> ObtenerEstadoAsync(int idUsuario);
    void InvalidarEstado(int idUsuario);
}

public class AuthService : IAuthService
{
    private const string MensajeCredenciales = "Correo o contraseña incorrectos.";
    private static readonly byte[] SalFicticia = new byte[32];
    private static readonly byte[] HashFicticio = new byte[64];

    private readonly IUsuarioRepository _usuarios;
    private readonly IMemoryCache _cache;

    public AuthService(IUsuarioRepository usuarios, IMemoryCache cache)
    {
        _usuarios = usuarios;
        _cache = cache;
    }

    public async Task<ResultadoLogin> IniciarSesionAsync(string correo, string clave)
    {
        var usuario = await _usuarios.AutenticarAsync(correo.Trim().ToLowerInvariant());
        if (usuario is null)
        {
            PasswordHasher.Verificar(clave, HashFicticio, SalFicticia);
            return new ResultadoLogin(false, MensajeCredenciales, null);
        }
        if (!PasswordHasher.Verificar(clave, usuario.ClaveHash, usuario.ClaveSalt))
            return new ResultadoLogin(false, MensajeCredenciales, null);
        if (usuario.Estado == "SUSPENDIDO")
            return new ResultadoLogin(false, $"Tu cuenta está suspendida. Motivo: {usuario.MotivoSuspension}", null);
        if (usuario.Estado == "INACTIVO")
            return new ResultadoLogin(false, "Tu cuenta está inactiva. Comunícate con el administrador.", null);
        await _usuarios.RegistrarAccesoAsync(usuario.IdUsuario);
        return new ResultadoLogin(true, string.Empty, usuario);
    }

    public ClaimsPrincipal CrearPrincipal(UsuarioAcceso u)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.IdUsuario.ToString()),
            new(ClaimTypes.Name, $"{u.Nombres} {u.Apellidos}"),
            new(ClaimTypes.Email, u.Correo),
            new(ClaimTypes.Role, u.Rol),
            new(ClaimsExtensions.TipoEstado, u.Estado)
        };
        if (u.IdCliente is int idCliente) claims.Add(new Claim(ClaimsExtensions.TipoIdCliente, idCliente.ToString()));
        if (u.IdTecnico is int idTecnico) claims.Add(new Claim(ClaimsExtensions.TipoIdTecnico, idTecnico.ToString()));
        if (!string.IsNullOrEmpty(u.EstadoVerificacion)) claims.Add(new Claim(ClaimsExtensions.TipoVerificacion, u.EstadoVerificacion));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public ClaimsPrincipal ActualizarEstado(ClaimsPrincipal actual, EstadoCuenta estado)
    {
        var claims = actual.Claims
            .Where(c => c.Type != ClaimsExtensions.TipoEstado && c.Type != ClaimsExtensions.TipoVerificacion)
            .ToList();
        claims.Add(new Claim(ClaimsExtensions.TipoEstado, estado.Estado));
        if (!string.IsNullOrEmpty(estado.EstadoVerificacion)) claims.Add(new Claim(ClaimsExtensions.TipoVerificacion, estado.EstadoVerificacion));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public Task<ResultadoOperacion> RegistrarClienteAsync(RegistroClienteVM modelo)
    {
        var error = ValidarDocumento(modelo.TipoDocumento, modelo.NumeroDocumento);
        if (error is not null) return Task.FromResult(new ResultadoOperacion(false, error));
        var (hash, sal) = PasswordHasher.Generar(modelo.Clave);
        return _usuarios.RegistrarClienteAsync(modelo, hash, sal);
    }

    public Task<ResultadoOperacion> RegistrarTecnicoAsync(RegistroTecnicoVM modelo)
    {
        var error = ValidarDocumento(modelo.TipoDocumento, modelo.NumeroDocumento);
        if (error is not null) return Task.FromResult(new ResultadoOperacion(false, error));
        var (hash, sal) = PasswordHasher.Generar(modelo.Clave);
        return _usuarios.RegistrarTecnicoAsync(modelo, hash, sal);
    }

    public async Task<ResultadoOperacion> CambiarClaveAsync(int idUsuario, string correo, string actual, string nueva)
    {
        var usuario = await _usuarios.AutenticarAsync(correo.Trim().ToLowerInvariant());
        if (usuario is null || usuario.IdUsuario != idUsuario || !PasswordHasher.Verificar(actual, usuario.ClaveHash, usuario.ClaveSalt))
            return new ResultadoOperacion(false, "La contraseña actual es incorrecta.");
        if (!PasswordHasher.CumplePolitica(nueva)) return new ResultadoOperacion(false, PasswordHasher.MensajePolitica);
        var (hash, sal) = PasswordHasher.Generar(nueva);
        return await _usuarios.CambiarClaveAsync(idUsuario, hash, sal);
    }

    public Task<EstadoCuenta?> ObtenerEstadoAsync(int idUsuario) =>
        _cache.GetOrCreateAsync($"estado:{idUsuario}", entrada =>
        {
            entrada.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
            return _usuarios.ObtenerEstadoAsync(idUsuario);
        });

    public void InvalidarEstado(int idUsuario) => _cache.Remove($"estado:{idUsuario}");

    public static string? ValidarDocumento(string tipo, string numero) => tipo switch
    {
        "DNI" => Regex.IsMatch(numero, @"^\d{8}$") ? null : "El DNI debe tener 8 dígitos.",
        "CE" => Regex.IsMatch(numero, @"^[A-Za-z0-9]{9,12}$") ? null : "El carné de extranjería debe tener entre 9 y 12 caracteres.",
        "PAS" => Regex.IsMatch(numero, @"^[A-Za-z0-9]{6,12}$") ? null : "El pasaporte debe tener entre 6 y 12 caracteres.",
        _ => "El tipo de documento no es válido."
    };
}
