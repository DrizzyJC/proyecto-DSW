using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class VerificacionController : BaseController
{
    private readonly ITecnicoRepository _tecnicos;
    private readonly IDocumentoRepository _documentos;
    private readonly IAuthService _auth;

    public VerificacionController(ITecnicoRepository tecnicos, IDocumentoRepository documentos, IAuthService auth)
    {
        _tecnicos = tecnicos;
        _documentos = documentos;
        _auth = auth;
    }

    public IActionResult Index(int? id)
    {
        ViewBag.IdAbrir = id;
        return View();
    }

    public async Task<IActionResult> Pendientes(string? estadoVerificacion, string? buscar, int? pagina, int? tam)
    {
        var estado = estadoVerificacion is "PENDIENTE" or "EN_REVISION" or "OBSERVADO" or "VERIFICADO" or "RECHAZADO" ? estadoVerificacion : "EN_REVISION";
        return JsonPagina(await _tecnicos.ListarAsync(Texto(buscar), estado, null, Pagina(pagina), Tam(tam)));
    }

    public async Task<IActionResult> Tecnico(int id)
    {
        var tecnico = await _tecnicos.ObtenerAsync(id);
        return tecnico is null ? NotFound() : Json(tecnico);
    }

    public async Task<IActionResult> Documentos(int idTecnico) => Json(await _documentos.ListarPorTecnicoAsync(idTecnico));

    [HttpPost]
    public async Task<IActionResult> RevisarDocumento([FromBody] RevisionRequest solicitud) =>
        JsonResultado(await _documentos.RevisarAsync(solicitud.Id, solicitud.Aprobado, solicitud.Observacion, IdUsuario));

    [HttpPost]
    public async Task<IActionResult> Resolver([FromBody] VerificacionRequest solicitud)
    {
        var tecnico = await _tecnicos.ObtenerAsync(solicitud.IdTecnico);
        var resultado = await _tecnicos.VerificarAsync(solicitud.IdTecnico, solicitud.Resultado, solicitud.Observacion, IdUsuario);
        if (resultado.Ok && tecnico is not null) _auth.InvalidarEstado(tecnico.IdUsuario);
        return JsonResultado(resultado);
    }
}
