using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class PerfilController : BaseController
{
    private readonly IClienteRepository _clientes;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IUsuarioRepository _usuarios;
    private readonly IUbicacionRepository _ubicacion;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IArchivoService _archivos;

    public PerfilController(IClienteRepository clientes, ITecnicoRepository tecnicos, IUsuarioRepository usuarios,
        IUbicacionRepository ubicacion, IEspecialidadRepository especialidades, IArchivoService archivos)
    {
        _clientes = clientes;
        _tecnicos = tecnicos;
        _usuarios = usuarios;
        _ubicacion = ubicacion;
        _especialidades = especialidades;
        _archivos = archivos;
    }

    public async Task<IActionResult> Index()
    {
        var modelo = await CargarAsync();
        if (modelo is null) return NotFound();
        await CargarCombosAsync();
        return View(modelo);
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] PerfilVM modelo, IFormFile? foto)
    {
        if (!ModelState.IsValid)
            return JsonError(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Revisa los datos ingresados.");

        if (User.IsInRole(Roles.Cliente))
        {
            if (string.IsNullOrWhiteSpace(modelo.Direccion) || string.IsNullOrWhiteSpace(modelo.IdDistrito))
                return JsonError("Ingresa tu dirección y selecciona tu distrito.");
            var cliente = new ClienteFila
            {
                IdCliente = IdCliente,
                Telefono = modelo.Telefono,
                Direccion = modelo.Direccion,
                IdDistrito = modelo.IdDistrito,
                Referencia = modelo.Referencia,
                Latitud = modelo.Latitud,
                Longitud = modelo.Longitud
            };
            return JsonResultado(await _clientes.ActualizarAsync(cliente, false));
        }

        if (User.IsInRole(Roles.Tecnico))
        {
            if (modelo.AniosExperiencia is < 0 or > 60) return JsonError("Los años de experiencia deben estar entre 0 y 60.");
            if (string.IsNullOrWhiteSpace(modelo.Descripcion) || modelo.Descripcion.Length is < 20 or > 500)
                return JsonError("La descripción debe tener entre 20 y 500 caracteres.");
            string? ruta = null;
            if (foto is { Length: > 0 })
            {
                var guardada = await _archivos.GuardarFotoAsync(foto);
                if (!guardada.Ok) return JsonError(guardada.Mensaje);
                ruta = guardada.Ruta;
            }
            var tecnico = new TecnicoFila
            {
                IdTecnico = IdTecnico,
                Telefono = modelo.Telefono,
                AniosExperiencia = modelo.AniosExperiencia,
                Descripcion = modelo.Descripcion,
                IdsEspecialidad = string.Join(",", modelo.IdsEspecialidad),
                IdsDistrito = string.Join(",", modelo.IdsDistrito),
                Latitud = modelo.Latitud,
                Longitud = modelo.Longitud,
                FotoRuta = ruta
            };
            var resultado = await _tecnicos.ActualizarAsync(tecnico, false);
            if (!resultado.Ok) return JsonResultado(resultado);
            var actual = await _tecnicos.ObtenerAsync(IdTecnico);
            var visible = actual is { TieneDisponibilidad: true } && modelo.IdsEspecialidad.Count > 0 && modelo.IdsDistrito.Count > 0;
            return Json(new
            {
                ok = true,
                mensaje = resultado.Mensaje,
                advertencia = visible || actual?.EstadoVerificacion != "VERIFICADO"
                    ? null
                    : "Tu perfil no será visible para los clientes hasta tener al menos una especialidad, un distrito y una franja de disponibilidad.",
                fotoRuta = actual?.FotoRuta
            });
        }

        return JsonError("Tu perfil de administrador se gestiona desde Usuarios.");
    }

    private async Task<PerfilVM?> CargarAsync()
    {
        if (User.IsInRole(Roles.Cliente))
        {
            var c = await _clientes.ObtenerAsync(IdCliente);
            if (c is null) return null;
            return new PerfilVM
            {
                Rol = Roles.Cliente, Nombres = c.Nombres, Apellidos = c.Apellidos, Correo = c.Correo, TipoDocumento = c.TipoDocumento,
                NumeroDocumento = c.NumeroDocumento, Telefono = c.Telefono, Direccion = c.Direccion, IdDistrito = c.IdDistrito,
                Referencia = c.Referencia, Latitud = c.Latitud, Longitud = c.Longitud
            };
        }
        if (User.IsInRole(Roles.Tecnico))
        {
            var t = await _tecnicos.ObtenerAsync(IdTecnico);
            if (t is null) return null;
            return new PerfilVM
            {
                Rol = Roles.Tecnico, Nombres = t.Nombres, Apellidos = t.Apellidos, Correo = t.Correo, TipoDocumento = t.TipoDocumento,
                NumeroDocumento = t.NumeroDocumento, Telefono = t.Telefono, AniosExperiencia = t.AniosExperiencia, Descripcion = t.Descripcion,
                FotoRuta = t.FotoRuta, EstadoVerificacion = t.EstadoVerificacion, TieneDisponibilidad = t.TieneDisponibilidad,
                Latitud = t.Latitud, Longitud = t.Longitud,
                IdsEspecialidad = Dividir(t.IdsEspecialidad).Select(int.Parse).ToList(), IdsDistrito = Dividir(t.IdsDistrito).ToList()
            };
        }
        var u = await _usuarios.ObtenerAsync(IdUsuario);
        if (u is null) return null;
        return new PerfilVM
        {
            Rol = Roles.Administrador, Nombres = u.Nombres, Apellidos = u.Apellidos, Correo = u.Correo, TipoDocumento = u.TipoDocumento,
            NumeroDocumento = u.NumeroDocumento, Telefono = u.Telefono
        };
    }

    private async Task CargarCombosAsync()
    {
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, false);
        ViewBag.DistritosCobertura = await _ubicacion.DistritosComboAsync(null, true);
        ViewBag.Especialidades = await _especialidades.ComboAsync();
    }

    private static IEnumerable<string> Dividir(string? csv) =>
        string.IsNullOrWhiteSpace(csv) ? Enumerable.Empty<string>() : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
