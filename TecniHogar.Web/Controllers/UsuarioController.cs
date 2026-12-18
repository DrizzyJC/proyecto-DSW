using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class UsuarioController : BaseController
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IAuthService _auth;

    public UsuarioController(IUsuarioRepository usuarios, IAuthService auth)
    {
        _usuarios = usuarios;
        _auth = auth;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> Listar(string? buscar, int? idRol, string? estado, int? pagina, int? tam) =>
        JsonPagina(await _usuarios.ListarAsync(Texto(buscar), idRol, Texto(estado), Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(int? id)
    {
        var usuario = id is > 0 ? await _usuarios.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", usuario ?? new UsuarioFila { TipoDocumento = "DNI", IdRol = 1 });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] UsuarioFila modelo)
    {
        var error = AuthService.ValidarDocumento(modelo.TipoDocumento, modelo.NumeroDocumento);
        if (error is not null) return JsonError(error);
        if (string.IsNullOrWhiteSpace(modelo.Nombres) || string.IsNullOrWhiteSpace(modelo.Apellidos) || string.IsNullOrWhiteSpace(modelo.Correo))
            return JsonError("Completa los nombres, apellidos y correo.");
        if (modelo.IdUsuario > 0) return JsonResultado(await _usuarios.ActualizarAsync(modelo));

        var temporal = PasswordHasher.GenerarTemporal();
        var (hash, sal) = PasswordHasher.Generar(temporal);
        modelo.IdRol = 1;
        var resultado = await _usuarios.InsertarAsync(modelo, hash, sal);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, id = resultado.Id, claveTemporal = resultado.Ok ? temporal : null });
    }

    [HttpPost]
    public async Task<IActionResult> Suspender([FromBody] SuspensionRequest solicitud)
    {
        if (solicitud.IdUsuario == IdUsuario) return JsonError("No puedes suspender tu propia cuenta.");
        var resultado = await _usuarios.SuspenderAsync(solicitud.IdUsuario, solicitud.Motivo, IdUsuario);
        if (resultado.Ok) _auth.InvalidarEstado(solicitud.IdUsuario);
        return JsonResultado(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Reactivar(int id)
    {
        var resultado = await _usuarios.ReactivarAsync(id, IdUsuario);
        if (resultado.Ok) _auth.InvalidarEstado(id);
        return JsonResultado(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> RestablecerClave(int id)
    {
        var temporal = PasswordHasher.GenerarTemporal();
        var (hash, sal) = PasswordHasher.Generar(temporal);
        var resultado = await _usuarios.RestablecerClaveAsync(id, hash, sal);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, claveTemporal = resultado.Ok ? temporal : null });
    }
}
