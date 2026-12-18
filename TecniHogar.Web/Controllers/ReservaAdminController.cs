using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class ReservaAdminController : BaseController
{
    private readonly IReservaService _reservas;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IUbicacionRepository _ubicacion;

    public ReservaAdminController(IReservaService reservas, IEspecialidadRepository especialidades, IUbicacionRepository ubicacion)
    {
        _reservas = reservas;
        _especialidades = especialidades;
        _ubicacion = ubicacion;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, false);
        return View();
    }

    public async Task<IActionResult> Listar(string? buscar, string? estados, string? desde, string? hasta, int? idEspecialidad, string? idDistrito, int? pagina, int? tam)
    {
        var filtro = new FiltroReservas
        {
            Buscar = Texto(buscar), Estados = Texto(estados), Desde = Fecha(desde), Hasta = Fecha(hasta),
            IdEspecialidad = idEspecialidad, IdDistrito = Texto(idDistrito), Pagina = Pagina(pagina), Tam = Tam(tam)
        };
        return JsonPagina(await _reservas.ListarAsync(filtro));
    }

    private static DateTime? Fecha(string? valor) =>
        DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) ? fecha : null;
}
