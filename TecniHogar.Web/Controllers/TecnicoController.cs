using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Cliente)]
public class TecnicoController : BaseController
{
    private readonly ITecnicoRepository _tecnicos;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IUbicacionRepository _ubicacion;
    private readonly IPostventaRepository _postventa;
    private readonly ICarritoService _carrito;
    private readonly ICotizacionService _cotizacion;
    private readonly IParametroRepository _parametros;

    public TecnicoController(ITecnicoRepository tecnicos, IEspecialidadRepository especialidades, IUbicacionRepository ubicacion,
        IPostventaRepository postventa, ICarritoService carrito, ICotizacionService cotizacion, IParametroRepository parametros)
    {
        _tecnicos = tecnicos;
        _especialidades = especialidades;
        _ubicacion = ubicacion;
        _postventa = postventa;
        _carrito = carrito;
        _cotizacion = cotizacion;
        _parametros = parametros;
    }

    public async Task<IActionResult> Buscar(int? idEspecialidad, string? idDistrito, decimal? puntajeMin, string? fecha, decimal? lat, decimal? lng,
        string? orden, int? pagina, int? tam)
    {
        if (!EsAjax())
        {
            ViewBag.Especialidades = await _especialidades.ComboAsync();
            ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, true);
            ViewBag.Carrito = _carrito.Obtener(HttpContext.Session);
            return View();
        }
        var filtro = new BusquedaTecnicoFiltro
        {
            IdEspecialidad = idEspecialidad,
            IdDistrito = Texto(idDistrito),
            PuntajeMin = Math.Clamp(puntajeMin ?? 0m, 0m, 5m),
            Fecha = DateTime.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var f) ? f : null,
            Lat = lat,
            Lng = lng,
            Orden = orden is "PUNTAJE" or "EXPERIENCIA" or "DISTANCIA" ? orden : "PUNTAJE",
            Pagina = Pagina(pagina),
            Tam = Tam(tam ?? 9)
        };
        return JsonPagina(await _tecnicos.BuscarAsync(filtro));
    }

    public async Task<IActionResult> Perfil(int id)
    {
        var perfil = await _tecnicos.ObtenerPerfilAsync(id, true);
        if (perfil is null) return View("NoDisponible");
        var carrito = _carrito.Obtener(HttpContext.Session);
        ViewBag.Calificaciones = await _postventa.ListarCalificacionesAsync(id, 1, 5);
        ViewBag.Carrito = carrito;
        ViewBag.DiasMaximo = int.TryParse(await _parametros.ObtenerAsync("DIAS_MAX_RESERVA"), out var dias) ? dias : 30;
        return View(perfil);
    }

    public async Task<IActionResult> Calificaciones(int id, int? pagina, int? tam) =>
        JsonPagina(await _postventa.ListarCalificacionesAsync(id, Pagina(pagina), Tam(tam ?? 5)));

    public async Task<IActionResult> Horarios(int idTecnico, string fecha, int? duracion)
    {
        if (!DateTime.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
            return JsonError("La fecha no es válida.");
        var minutos = duracion ?? 0;
        if (minutos <= 0)
        {
            var carrito = _carrito.Obtener(HttpContext.Session);
            minutos = carrito.Items.Any(i => i.Tipo == "S") ? (await _cotizacion.CalcularAsync(carrito, null)).DuracionMinutos : 0;
        }
        var libres = await _tecnicos.HorariosLibresAsync(idTecnico, dia, minutos > 0 ? minutos : 60);
        return Json(new
        {
            duracion = minutos > 0 ? minutos : 60,
            horarios = libres.Select(h => new { inicio = h.Inicio.Hora(), fin = h.Fin.Hora() })
        });
    }
}
