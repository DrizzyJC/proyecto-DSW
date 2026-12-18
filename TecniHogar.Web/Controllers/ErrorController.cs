using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;

namespace TecniHogar.Web.Controllers;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class ErrorController : BaseController
{
    public IActionResult Index(int? codigo)
    {
        var estado = codigo is >= 400 and < 600 ? codigo.Value : 500;
        Response.StatusCode = estado;
        var mensaje = estado switch
        {
            404 => "No encontramos la página que buscas.",
            403 => "No tienes permiso para acceder a este recurso.",
            401 => "Tu sesión expiró. Inicia sesión nuevamente.",
            _ => "Ocurrió un problema inesperado. Intenta nuevamente en unos minutos."
        };
        if (EsAjax()) return Json(new { ok = false, mensaje });
        ViewBag.Codigo = estado;
        ViewBag.Mensaje = mensaje;
        return View();
    }

    public IActionResult AccesoDenegado()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        if (EsAjax()) return Json(new { ok = false, mensaje = "No tienes permiso para realizar esta acción." });
        return View();
    }
}
