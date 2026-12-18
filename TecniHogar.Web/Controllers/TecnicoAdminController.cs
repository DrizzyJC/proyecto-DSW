using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class TecnicoAdminController : BaseController
{
    private readonly ITecnicoRepository _tecnicos;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IUbicacionRepository _ubicacion;
    private readonly IAuthService _auth;

    public TecnicoAdminController(ITecnicoRepository tecnicos, IEspecialidadRepository especialidades, IUbicacionRepository ubicacion, IAuthService auth)
    {
        _tecnicos = tecnicos;
        _especialidades = especialidades;
        _ubicacion = ubicacion;
        _auth = auth;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> Listar(string? buscar, string? estadoVerificacion, string? estado, int? pagina, int? tam) =>
        JsonPagina(await _tecnicos.ListarAsync(Texto(buscar), Texto(estadoVerificacion), Texto(estado), Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(int? id)
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, true);
        var tecnico = id is > 0 ? await _tecnicos.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", tecnico ?? new TecnicoFila { TipoDocumento = "DNI" });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] TecnicoFila modelo, [FromForm] List<int> especialidades, [FromForm] List<string> distritos)
    {
        var error = AuthService.ValidarDocumento(modelo.TipoDocumento, modelo.NumeroDocumento);
        if (error is not null) return JsonError(error);
        if (string.IsNullOrWhiteSpace(modelo.Nombres) || string.IsNullOrWhiteSpace(modelo.Apellidos) || string.IsNullOrWhiteSpace(modelo.Correo))
            return JsonError("Completa los nombres, apellidos y correo.");
        if (modelo.AniosExperiencia is < 0 or > 60) return JsonError("Los años de experiencia deben estar entre 0 y 60.");
        if (string.IsNullOrWhiteSpace(modelo.Descripcion) || modelo.Descripcion.Length is < 20 or > 500)
            return JsonError("La descripción debe tener entre 20 y 500 caracteres.");
        if (especialidades.Count == 0 || distritos.Count == 0) return JsonError("Selecciona al menos una especialidad y un distrito de atención.");
        modelo.IdsEspecialidad = string.Join(",", especialidades);
        modelo.IdsDistrito = string.Join(",", distritos);

        if (modelo.IdTecnico > 0) return JsonResultado(await _tecnicos.ActualizarAsync(modelo, true));

        var temporal = PasswordHasher.GenerarTemporal();
        var (hash, sal) = PasswordHasher.Generar(temporal);
        var resultado = await _tecnicos.InsertarAsync(modelo, hash, sal);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, id = resultado.Id, claveTemporal = resultado.Ok ? temporal : null });
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        var tecnico = await _tecnicos.ObtenerAsync(id);
        var resultado = await _tecnicos.CambiarEstadoAsync(id, activo);
        if (resultado.Ok && tecnico is not null) _auth.InvalidarEstado(tecnico.IdUsuario);
        return JsonResultado(resultado);
    }
}
