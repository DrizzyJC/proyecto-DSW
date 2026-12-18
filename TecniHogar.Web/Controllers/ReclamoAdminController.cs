using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class ReclamoAdminController : BaseController
{
    private readonly IPostventaRepository _postventa;

    public ReclamoAdminController(IPostventaRepository postventa) => _postventa = postventa;

    public IActionResult Index(int? id)
    {
        ViewBag.IdResaltado = id;
        return View();
    }

    public async Task<IActionResult> Listar(string? estado, string? tipo, string? buscar, int? pagina, int? tam) =>
        JsonPagina(await _postventa.ListarReclamosAsync(Texto(estado), Texto(tipo), Texto(buscar), Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Detalle(int id)
    {
        var reclamo = await _postventa.ObtenerReclamoAsync(id);
        return reclamo is null ? NotFound() : Json(reclamo);
    }

    [HttpPost]
    public async Task<IActionResult> Responder([FromBody] AtencionReclamoRequest solicitud) =>
        JsonResultado(await _postventa.ResponderReclamoAsync(solicitud.IdReclamo, IdUsuario, solicitud.Estado, solicitud.Respuesta));
}
