using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class ClienteController : BaseController
{
    private readonly IClienteRepository _clientes;
    private readonly IUbicacionRepository _ubicacion;
    private readonly IAuthService _auth;

    public ClienteController(IClienteRepository clientes, IUbicacionRepository ubicacion, IAuthService auth)
    {
        _clientes = clientes;
        _ubicacion = ubicacion;
        _auth = auth;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> Listar(string? buscar, string? estado, int? pagina, int? tam) =>
        JsonPagina(await _clientes.ListarAsync(Texto(buscar), Texto(estado), Pagina(pagina), Tam(tam)));

    public async Task<IActionResult> Formulario(int? id)
    {
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, false);
        var cliente = id is > 0 ? await _clientes.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", cliente ?? new ClienteFila { TipoDocumento = "DNI" });
    }

    [HttpPost]
    public async Task<IActionResult> Guardar([FromForm] ClienteFila modelo)
    {
        var error = AuthService.ValidarDocumento(modelo.TipoDocumento, modelo.NumeroDocumento);
        if (error is not null) return JsonError(error);
        if (string.IsNullOrWhiteSpace(modelo.Nombres) || string.IsNullOrWhiteSpace(modelo.Apellidos) || string.IsNullOrWhiteSpace(modelo.Correo)
            || string.IsNullOrWhiteSpace(modelo.Direccion) || string.IsNullOrWhiteSpace(modelo.IdDistrito))
            return JsonError("Completa los nombres, apellidos, correo, dirección y distrito.");
        if (modelo.IdCliente > 0) return JsonResultado(await _clientes.ActualizarAsync(modelo, true));

        var temporal = PasswordHasher.GenerarTemporal();
        var (hash, sal) = PasswordHasher.Generar(temporal);
        var resultado = await _clientes.InsertarAsync(modelo, hash, sal);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, id = resultado.Id, claveTemporal = resultado.Ok ? temporal : null });
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        var cliente = await _clientes.ObtenerAsync(id);
        var resultado = await _clientes.CambiarEstadoAsync(id, activo);
        if (resultado.Ok && cliente is not null) _auth.InvalidarEstado(cliente.IdUsuario);
        return JsonResultado(resultado);
    }
}
