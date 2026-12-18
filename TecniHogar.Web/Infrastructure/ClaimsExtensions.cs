using System.Security.Claims;

namespace TecniHogar.Web.Infrastructure;

public static class ClaimsExtensions
{
    public const string TipoIdCliente = "IdCliente";
    public const string TipoIdTecnico = "IdTecnico";
    public const string TipoEstado = "EstadoCuenta";
    public const string TipoVerificacion = "Verificacion";

    public static int ObtenerIdUsuario(this ClaimsPrincipal usuario) => Entero(usuario, ClaimTypes.NameIdentifier);

    public static int ObtenerIdCliente(this ClaimsPrincipal usuario) => Entero(usuario, TipoIdCliente);

    public static int ObtenerIdTecnico(this ClaimsPrincipal usuario) => Entero(usuario, TipoIdTecnico);

    public static string ObtenerNombre(this ClaimsPrincipal usuario) => usuario.Identity?.Name ?? string.Empty;

    public static string ObtenerCorreo(this ClaimsPrincipal usuario) => usuario.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public static string ObtenerRol(this ClaimsPrincipal usuario) => usuario.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public static bool EsTecnicoPendiente(this ClaimsPrincipal usuario) =>
        usuario.IsInRole(Roles.Tecnico) && usuario.FindFirstValue(TipoEstado) == "PENDIENTE";

    private static int Entero(ClaimsPrincipal usuario, string tipo) =>
        int.TryParse(usuario.FindFirstValue(tipo), out var valor) ? valor : 0;
}
