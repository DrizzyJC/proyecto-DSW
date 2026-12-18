using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class ServicioController : BaseController
{
    private readonly IServicioRepository _servicios;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IReservaService _reservas;

    public ServicioController(IServicioRepository servicios, IEspecialidadRepository especialidades, IReservaService reservas)
    {
        _servicios = servicios;
        _especialidades = especialidades;
        _reservas = reservas;
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Index()
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        return View();
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Listar(string? buscar, int? idEspecialidad, bool? estado, int? pagina, int? tam) =>
        JsonPagina(await _servicios.ListarAsync(Texto(buscar), idEspecialidad, estado, Pagina(pagina), Tam(tam)));

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Formulario(int? id)
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        var servicio = id is > 0 ? await _servicios.ObtenerAsync(id.Value) : null;
        return PartialView("_Form", servicio ?? new ServicioFila { Estado = true, DuracionMinutos = 60 });
    }

    [HttpPost, Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Guardar([FromForm] ServicioFila modelo)
    {
        if (string.IsNullOrWhiteSpace(modelo.Nombre)) return JsonError("Ingresa el nombre del servicio.");
        return JsonResultado(modelo.IdServicio > 0 ? await _servicios.ActualizarAsync(modelo) : await _servicios.InsertarAsync(modelo));
    }

    [HttpPost, Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> CambiarEstado(int id, bool estado) => JsonResultado(await _servicios.CambiarEstadoAsync(id, estado));

    [Authorize(Roles = Roles.Tecnico)]
    public IActionResult EnCurso() => View();

    [Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> ListarEnCurso(int? pagina, int? tam)
    {
        var filtro = new FiltroReservas { Estados = "2,3,4", Ascendente = true, Pagina = Pagina(pagina), Tam = Tam(tam ?? 20) };
        return JsonPagina(await _reservas.ListarPorTecnicoAsync(IdTecnico, filtro));
    }

    [HttpPost, Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> Iniciar([FromBody] CancelarReservaRequest solicitud) =>
        JsonResultado(await _reservas.IniciarAsync(solicitud.IdReserva, IdTecnico));

    [HttpPost, Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> Finalizar([FromBody] FinalizarServicioRequest solicitud)
    {
        var resultado = await _reservas.FinalizarAsync(solicitud.IdReserva, IdTecnico, solicitud.CostoFinal, solicitud.Detalle);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, saldo = resultado.Saldo });
    }

    [HttpPost, Authorize(Roles = Roles.Tecnico)]
    public async Task<IActionResult> RegistrarCobro([FromBody] CobroRequest solicitud) =>
        JsonResultado(await _reservas.PagarSaldoAsync(User, solicitud));
}
