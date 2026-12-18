using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class DistritoController : BaseController
{
    private readonly IUbicacionRepository _ubicacion;

    public DistritoController(IUbicacionRepository ubicacion) => _ubicacion = ubicacion;

    public async Task<IActionResult> Index()
    {
        ViewBag.Provincias = await _ubicacion.ProvinciasAsync(null);
        return View();
    }

    public async Task<IActionResult> Listar(string? buscar, string? idProvincia, bool? esCobertura, bool? estado, int? pagina, int? tam) =>
        JsonPagina(await _ubicacion.ListarAsync(Texto(buscar), Texto(idProvincia), esCobertura, estado, Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(string? id)
    {
        ViewBag.Provincias = await _ubicacion.ProvinciasAsync(null);
        var distrito = string.IsNullOrWhiteSpace(id) ? null : await _ubicacion.ObtenerAsync(id);
        ViewBag.EsNuevo = distrito is null;
        return PartialView("_Form", distrito ?? new DistritoFila { Estado = true, EsCobertura = true });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] DistritoFila modelo, bool esNuevo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre)) return JsonError("Ingresa el nombre del distrito.");
        return JsonResultado(esNuevo ? await _ubicacion.InsertarAsync(modelo) : await _ubicacion.ActualizarAsync(modelo));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarCobertura(string id, bool? esCobertura, bool? estado) =>
        JsonResultado(await _ubicacion.CambiarCoberturaAsync(id, esCobertura, estado));
}
