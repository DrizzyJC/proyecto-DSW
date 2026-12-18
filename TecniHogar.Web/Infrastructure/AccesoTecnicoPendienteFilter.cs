using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TecniHogar.Web.Infrastructure;

public class AccesoTecnicoPendienteFilter : IAuthorizationFilter
{
    private static readonly HashSet<string> Permitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "Inicio", "Cuenta", "Perfil", "Documento", "Notificacion", "Error", "Ubigeo"
    };

    public void OnAuthorization(AuthorizationFilterContext contexto)
    {
        if (!contexto.HttpContext.User.EsTecnicoPendiente()) return;
        if (contexto.RouteData.Values["controller"] is string controlador && Permitidos.Contains(controlador)) return;
        contexto.Result = new ForbidResult();
    }
}
