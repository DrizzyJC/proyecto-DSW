using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Cliente)]
public class PagoController : BaseController
{
    private readonly IReservaService _reservas;

    public PagoController(IReservaService reservas) => _reservas = reservas;

    [HttpPost]
    public async Task<IActionResult> PagarSaldo([FromBody] CobroRequest solicitud) =>
        JsonResultado(await _reservas.PagarSaldoAsync(User, solicitud));
}
