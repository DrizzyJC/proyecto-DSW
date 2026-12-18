using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class EspecialidadController : BaseController
{
    private readonly IEspecialidadRepository _especialidades;

    public EspecialidadController(IEspecialidadRepository especialidades) => _especialidades = especialidades;

    public IActionResult Index() => View();

    public async Task<IActionResult> Listar(string? buscar, bool? estado, int? pagina, int? tam) =>
        JsonPagina(await _especialidades.ListarAsync(Texto(buscar), estado, Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(int? id)
    {
        var especialidad = id is > 0 ? await _especialidades.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", especialidad ?? new EspecialidadFila { Estado = true });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] EspecialidadFila modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre)) return JsonError("Ingresa el nombre de la especialidad.");
        return JsonResultado(modelo.IdEspecialidad > 0 ? await _especialidades.ActualizarAsync(modelo) : await _especialidades.InsertarAsync(modelo));
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, bool estado) => JsonResultado(await _especialidades.CambiarEstadoAsync(id, estado));
}
