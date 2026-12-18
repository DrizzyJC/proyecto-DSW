using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Tecnico)]
public class HistorialController : BaseController
{
    private readonly IReservaService _reservas;
    private readonly IEspecialidadRepository _especialidades;

    public HistorialController(IReservaService reservas, IEspecialidadRepository especialidades)
    {
        _reservas = reservas;
        _especialidades = especialidades;
    }

    public async Task<IActionResult> Index(int? id)
    {
        if (id is > 0) return RedirectToAction("Detalle", "Reserva", new { id });
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        return View();
    }

    public async Task<IActionResult> Listar(string? estados, string? desde, string? hasta, int? idEspecialidad, int? pagina, int? tam)
    {
        var filtro = new FiltroReservas
        {
            Estados = Texto(estados), Desde = Fecha(desde), Hasta = Fecha(hasta), IdEspecialidad = idEspecialidad,
            Pagina = Pagina(pagina), Tam = Tam(tam)
        };
        return JsonPagina(await _reservas.ListarPorTecnicoAsync(IdTecnico, filtro));
    }

    private static DateTime? Fecha(string? valor) =>
        DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) ? fecha : null;
}
