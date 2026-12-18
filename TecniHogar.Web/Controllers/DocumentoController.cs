using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class DocumentoController : BaseController
{
    private static readonly string[] Tipos = { "DNI", "ANTECEDENTES", "CERTIFICADO", "FOTO" };

    private readonly IDocumentoRepository _documentos;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IArchivoService _archivos;

    public DocumentoController(IDocumentoRepository documentos, ITecnicoRepository tecnicos, IArchivoService archivos)
    {
        _documentos = documentos;
        _tecnicos = tecnicos;
        _archivos = archivos;
    }

    [Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> Index()
    {
        ViewBag.Tecnico = await _tecnicos.ObtenerAsync(IdTecnico);
        return View(await _documentos.ListarPorTecnicoAsync(IdTecnico));
    }

    [HttpPost, Authorize(Roles = Roles.Tecnico)]
    [RequestSizeLimit(12 * 1024 * 1024)]
    public async Task<IActionResult> Subir(string tipo, IFormFile? archivo)
    {
        tipo = (tipo ?? string.Empty).Trim().ToUpperInvariant();
        if (!Tipos.Contains(tipo)) return JsonError("El tipo de documento no es válido.");
        if (archivo is null) return JsonError("Selecciona un archivo.");
        var guardado = await _archivos.GuardarDocumentoAsync(archivo);
        if (!guardado.Ok) return JsonError(guardado.Mensaje);
        var nombre = Path.GetFileName(archivo.FileName);
        if (nombre.Length > 150) nombre = nombre[^150..];
        var resultado = await _documentos.InsertarAsync(IdTecnico, tipo, nombre, guardado.Ruta, guardado.ContentType, guardado.Tamano);
        if (!resultado.Ok) _archivos.EliminarDocumento(guardado.Ruta);
        return JsonResultado(resultado);
    }

    public async Task<IActionResult> Ver(int id)
    {
        var documento = await _documentos.ObtenerAsync(id);
        if (documento is null) return NotFound();
        if (!User.IsInRole(Roles.Administrador) && documento.IdUsuarioTecnico != IdUsuario) return Forbid();
        var flujo = _archivos.AbrirDocumento(documento.RutaArchivo);
        if (flujo is null) return NotFound();
        Response.Headers["Content-Disposition"] = $"inline; filename=\"{Uri.EscapeDataString(documento.NombreOriginal)}\"";
        return File(flujo, documento.ContentType);
    }
}
