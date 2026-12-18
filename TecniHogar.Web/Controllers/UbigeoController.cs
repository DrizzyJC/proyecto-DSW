using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[AllowAnonymous]
public class UbigeoController : BaseController
{
    private readonly IUbicacionRepository _ubicacion;

    public UbigeoController(IUbicacionRepository ubicacion) => _ubicacion = ubicacion;

    public async Task<IActionResult> Departamentos() => Json(await _ubicacion.DepartamentosAsync());

    public async Task<IActionResult> Provincias(string? idDepartamento) => Json(await _ubicacion.ProvinciasAsync(Texto(idDepartamento)));

    public async Task<IActionResult> Distritos(string? idProvincia, bool soloCobertura = true) =>
        Json(await _ubicacion.DistritosComboAsync(Texto(idProvincia), soloCobertura));
}
