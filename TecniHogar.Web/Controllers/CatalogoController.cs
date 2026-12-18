using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Cliente)]
public class CatalogoController : BaseController
{
    private readonly IServicioRepository _servicios;
    private readonly IMaterialRepository _materiales;
    private readonly IEspecialidadRepository _especialidades;

    public CatalogoController(IServicioRepository servicios, IMaterialRepository materiales, IEspecialidadRepository especialidades)
    {
        _servicios = servicios;
        _materiales = materiales;
        _especialidades = especialidades;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        return View();
    }

    public async Task<IActionResult> Servicios(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string? orden, int? pagina, int? tam) =>
        JsonPagina(await _servicios.CatalogoAsync(Texto(buscar), idEspecialidad, precioMin, precioMax, Orden(orden), Pagina(pagina), Tam(tam ?? 12)));

    public async Task<IActionResult> Materiales(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string? orden, int? pagina, int? tam) =>
        JsonPagina(await _materiales.CatalogoAsync(Texto(buscar), idEspecialidad, precioMin, precioMax, Orden(orden), Pagina(pagina), Tam(tam ?? 12)));

    public async Task<IActionResult> Detalle(string tipo, int id)
    {
        if (tipo == "S")
        {
            var servicio = await _servicios.ObtenerAsync(id);
            return servicio is { Estado: true, EspecialidadActiva: true } ? Json(servicio) : NotFound();
        }
        var material = await _materiales.ObtenerAsync(id);
        return material is { Estado: true, EspecialidadActiva: true } ? Json(material) : NotFound();
    }

    private static string Orden(string? orden) => orden is "PRECIO_ASC" or "PRECIO_DESC" or "DURACION" ? orden : "NOMBRE";
}
