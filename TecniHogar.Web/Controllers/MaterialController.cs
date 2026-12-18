using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class MaterialController : BaseController
{
    private readonly IMaterialRepository _materiales;
    private readonly IEspecialidadRepository _especialidades;

    public MaterialController(IMaterialRepository materiales, IEspecialidadRepository especialidades)
    {
        _materiales = materiales;
        _especialidades = especialidades;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        return View();
    }

    public async Task<IActionResult> Listar(string? buscar, int? idEspecialidad, bool? estado, bool soloStockBajo, int? pagina, int? tam) =>
        JsonPagina(await _materiales.ListarAsync(Texto(buscar), idEspecialidad, estado, soloStockBajo, Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(int? id)
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        var material = id is > 0 ? await _materiales.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", material ?? new MaterialFila { Estado = true });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] MaterialFila modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Codigo) || string.IsNullOrWhiteSpace(modelo.Nombre) || string.IsNullOrWhiteSpace(modelo.UnidadMedida))
            return JsonError("Completa el código, el nombre y la unidad de medida.");
        return JsonResultado(modelo.IdMaterial > 0 ? await _materiales.ActualizarAsync(modelo) : await _materiales.InsertarAsync(modelo));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, bool estado) => JsonResultado(await _materiales.CambiarEstadoAsync(id, estado));

    [HttpPost]
    public async Task<IActionResult> AjustarStock([FromBody] AjusteStockRequest solicitud)
    {
        var resultado = await _materiales.AjustarStockAsync(solicitud.IdMaterial, solicitud.Cantidad, solicitud.Motivo, IdUsuario);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, stockActual = resultado.StockActual, stockBajo = resultado.StockBajo });
    }
}
