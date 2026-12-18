using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Cliente)]
public class ReclamoController : BaseController
{
    private readonly IPostventaRepository _postventa;
    private readonly IReservaService _reservas;

    public ReclamoController(IPostventaRepository postventa, IReservaService reservas)
    {
        _postventa = postventa;
        _reservas = reservas;
    }

    public async Task<IActionResult> Nuevo(int idReserva)
    {
        var reserva = await _reservas.ObtenerDetalleAsync(idReserva);
        if (reserva is null) return NotFound();
        if (reserva.IdCliente != IdCliente) return Forbid();
        return View(reserva);
    }

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] ReclamoRequest solicitud)
    {
        if (solicitud.Tipo is not ("RECLAMO" or "QUEJA")) return JsonError("Selecciona si es un reclamo o una queja.");
        if (string.IsNullOrWhiteSpace(solicitud.Detalle) || solicitud.Detalle.Length > 1000) return JsonError("Describe lo ocurrido (máximo 1000 caracteres).");
        if (string.IsNullOrWhiteSpace(solicitud.PedidoConsumidor) || solicitud.PedidoConsumidor.Length > 500) return JsonError("Indica tu pedido (máximo 500 caracteres).");
        if (!solicitud.AceptaDatos) return JsonError("Debes aceptar el tratamiento de datos personales.");
        return JsonResultado(await _postventa.RegistrarReclamoAsync(IdCliente, solicitud));
    }

    public async Task<IActionResult> Mis(int? pagina, int? tam)
    {
        if (!EsAjax()) return View();
        return JsonPagina(await _postventa.ListarReclamosPorClienteAsync(IdCliente, Pagina(pagina), Tam(tam)));
    }
}
