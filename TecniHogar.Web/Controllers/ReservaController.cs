using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize]
public class ReservaController : BaseController
{
    private readonly ICarritoService _carrito;
    private readonly ICotizacionService _cotizacion;
    private readonly IPagoService _pagos;
    private readonly IReservaService _reservas;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IClienteRepository _clientes;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IParametroRepository _parametros;

    public ReservaController(ICarritoService carrito, ICotizacionService cotizacion, IPagoService pagos, IReservaService reservas,
        ITecnicoRepository tecnicos, IClienteRepository clientes, IEspecialidadRepository especialidades, IParametroRepository parametros)
    {
        _carrito = carrito;
        _cotizacion = cotizacion;
        _pagos = pagos;
        _reservas = reservas;
        _tecnicos = tecnicos;
        _clientes = clientes;
        _especialidades = especialidades;
        _parametros = parametros;
    }

    [Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> Checkout()
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        if (!carrito.Items.Any(i => i.Tipo == "S"))
        {
            TempData["Error"] = "Agrega al menos un servicio al carrito para continuar.";
            return RedirectToAction("Index", "Carrito");
        }
        if (carrito.IdTecnico is not int idTecnico)
        {
            TempData["Error"] = "Elige un técnico para continuar con la reserva.";
            return RedirectToAction("Buscar", "Tecnico");
        }
        var perfil = await _tecnicos.ObtenerPerfilAsync(idTecnico, true);
        if (perfil is null)
        {
            TempData["Error"] = "El técnico elegido ya no está disponible. Elige otro.";
            return RedirectToAction("Buscar", "Tecnico");
        }
        var cliente = await _clientes.ObtenerAsync(IdCliente) ?? new ClienteFila();
        var idDistrito = perfil.Distritos.Any(d => d.IdDistrito == cliente.IdDistrito) ? cliente.IdDistrito : perfil.Distritos.FirstOrDefault()?.IdDistrito ?? string.Empty;
        var dias = int.TryParse(await _parametros.ObtenerAsync("DIAS_MAX_RESERVA"), out var maximo) ? maximo : 30;
        var modelo = new CheckoutVM
        {
            Carrito = carrito,
            Cotizacion = await _cotizacion.CalcularAsync(carrito, idDistrito),
            Tecnico = perfil,
            Cliente = cliente,
            Distritos = perfil.Distritos,
            IdDistrito = idDistrito,
            FechaMinima = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            FechaMaxima = DateTime.Today.AddDays(dias).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        return View(modelo);
    }

    [HttpPost, Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> Confirmar([FromBody] ConfirmarReservaRequest req)
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        if (carrito.Items.Count == 0) return JsonError("Tu carrito está vacío.");
        if (carrito.IdTecnico is null || carrito.IdTecnico != req.IdTecnico) return JsonError("El técnico del carrito no coincide con el seleccionado.");
        if (string.IsNullOrWhiteSpace(req.IdDistrito)) return JsonError("Selecciona el distrito del servicio.");
        if (!DateTime.TryParseExact(req.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)
            || !TimeSpan.TryParseExact(req.Hora, @"hh\:mm", CultureInfo.InvariantCulture, out var hora))
            return JsonError("Selecciona la fecha y el horario del servicio.");

        var cotizacion = await _cotizacion.CalcularAsync(carrito, req.IdDistrito);
        if (!cotizacion.Ok) return JsonError(cotizacion.Mensaje);
        if (!cotizacion.Servicios.Any(s => s.Activo)) return JsonError("Los servicios del carrito ya no están disponibles.");

        var libres = await _tecnicos.HorariosLibresAsync(req.IdTecnico, fecha, cotizacion.DuracionMinutos);
        if (libres.All(h => h.Inicio != hora))
            return Json(new { ok = false, mensaje = "El horario seleccionado ya no está disponible. Elige otro horario.", horarioOcupado = true });

        var pago = await _pagos.AutorizarAnticipoAsync(cotizacion.Anticipo, req.Metodo, req.UltimosDigitos);
        if (!pago.Aprobado) return JsonError(pago.Mensaje);

        var resultado = await _reservas.RegistrarAsync(IdCliente, IdUsuario, req, pago, cotizacion);
        if (resultado.Id == 0)
            return Json(new { ok = false, mensaje = resultado.Mensaje, horarioOcupado = resultado.Mensaje.Contains("horario", StringComparison.OrdinalIgnoreCase) });

        _carrito.Vaciar(HttpContext.Session);
        return Json(new { ok = true, mensaje = resultado.Mensaje, id = resultado.Id, numero = resultado.Numero, url = Url.Action("Comprobante", new { id = resultado.Id }) });
    }

    [Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> MisReservas()
    {
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        return View();
    }

    [Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> Listar(string? estados, string? desde, string? hasta, int? idEspecialidad, int? pagina, int? tam)
    {
        var filtro = new FiltroReservas
        {
            Estados = Texto(estados), Desde = Fecha(desde), Hasta = Fecha(hasta), IdEspecialidad = idEspecialidad,
            Pagina = Pagina(pagina), Tam = Tam(tam)
        };
        return JsonPagina(await _reservas.ListarPorClienteAsync(IdCliente, filtro));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var detalle = await _reservas.ObtenerDetalleAsync(id);
        if (detalle is null) return NotFound();
        if (!ReservaService.PuedeVer(detalle, User)) return Forbid();
        ViewBag.Reembolso = User.IsInRole(Roles.Tecnico) ? 0m : await _reservas.CalcularReembolsoAsync(detalle, User.IsInRole(Roles.Cliente));
        return View(detalle);
    }

    [Authorize(Roles = Roles.Cliente + "," + Roles.Administrador)]
    public async Task<IActionResult> Reembolso(int id)
    {
        var detalle = await _reservas.ObtenerDetalleAsync(id);
        if (detalle is null) return NotFound();
        if (!ReservaService.PuedeVer(detalle, User)) return Forbid();
        return Json(new { monto = await _reservas.CalcularReembolsoAsync(detalle, User.IsInRole(Roles.Cliente)), estado = detalle.IdEstado, anticipo = detalle.AnticipoNeto });
    }

    public async Task<IActionResult> Comprobante(int id)
    {
        var detalle = await _reservas.ObtenerDetalleAsync(id);
        if (detalle is null) return NotFound();
        if (!ReservaService.PuedeVer(detalle, User)) return Forbid();
        return View(detalle);
    }

    [HttpPost, Authorize(Roles = Roles.Cliente + "," + Roles.Administrador)]
    public async Task<IActionResult> Cancelar([FromBody] CancelarReservaRequest solicitud) =>
        JsonResultado(await _reservas.CancelarAsync(User, solicitud.IdReserva, solicitud.Motivo));

    [HttpPost, Authorize(Roles = Roles.Cliente)]
    public async Task<IActionResult> ContratarDeNuevo(int id)
    {
        var resultado = await _carrito.CargarDesdeReservaAsync(HttpContext.Session, id, IdCliente);
        var carrito = _carrito.Obtener(HttpContext.Session);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, url = resultado.Ok ? Url.Action("Index", "Carrito") : null, sinTecnico = carrito.IdTecnico is null });
    }

    private static DateTime? Fecha(string? valor) =>
        DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) ? fecha : null;
}
