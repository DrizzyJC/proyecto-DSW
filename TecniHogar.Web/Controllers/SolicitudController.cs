using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Tecnico)]
public class SolicitudController : BaseController
{
    private readonly IReservaService _reservas;

    public SolicitudController(IReservaService reservas) => _reservas = reservas;

    public IActionResult Index(int? id)
    {
        ViewBag.IdResaltado = id;
        return View();
    }

    public async Task<IActionResult> Listar(int? pagina, int? tam)
    {
        var filtro = new FiltroReservas { Estados = "1", Ascendente = true, Pagina = Pagina(pagina), Tam = Tam(tam) };
        return JsonPagina(await _reservas.ListarPorTecnicoAsync(IdTecnico, filtro));
    }

    [HttpPost]
    public async Task<IActionResult> Responder([FromBody] ResponderSolicitudRequest solicitud)
    {
        var respuesta = await _reservas.ResponderAsync(solicitud.IdReserva, IdTecnico, solicitud.Acepta, solicitud.Motivo);
        return Json(new { ok = respuesta.Ok, mensaje = respuesta.Mensaje, nuevoEstado = respuesta.NuevoEstado });
    }
}
