using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class NotificacionController : BaseController
{
    private readonly INotificacionService _notificaciones;

    public NotificacionController(INotificacionService notificaciones) => _notificaciones = notificaciones;

    public IActionResult Index() => View();

    public async Task<IActionResult> Contador() => Json(new { sinLeer = await _notificaciones.ContarAsync(IdUsuario) });

    public async Task<IActionResult> Listar(int? pagina, int? tam, bool soloNoLeidas = false) =>
        JsonPagina(await _notificaciones.ListarAsync(IdUsuario, soloNoLeidas, Pagina(pagina), Tam(tam)));

    [HttpPost]
    public async Task<IActionResult> Leer(int? id)
    {
        await _notificaciones.MarcarLeidaAsync(IdUsuario, id);
        return Json(new { ok = true });
    }
}
