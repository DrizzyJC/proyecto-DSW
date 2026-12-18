using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class CalificacionController : BaseController
{
    private readonly IReservaService _reservas;
    private readonly IPostventaRepository _postventa;

    public CalificacionController(IReservaService reservas, IPostventaRepository postventa)
    {
        _reservas = reservas;
        _postventa = postventa;
    }

    [HttpPost, Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> Registrar([FromBody] CalificarRequest solicitud) =>
        JsonResultado(await _reservas.CalificarAsync(IdCliente, solicitud));

    [Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> Mis(int? pagina, int? tam) =>
        JsonPagina(await _postventa.ListarCalificacionesAsync(IdTecnico, Pagina(pagina), Tam(tam)));
}
