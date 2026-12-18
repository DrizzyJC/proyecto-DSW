using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Cliente)]
public class CarritoController : BaseController
{
    private readonly ICarritoService _carrito;
    private readonly ICotizacionService _cotizacion;
    private readonly IClienteRepository _clientes;
    private readonly IUbicacionRepository _ubicacion;

    public CarritoController(ICarritoService carrito, ICotizacionService cotizacion, IClienteRepository clientes, IUbicacionRepository ubicacion)
    {
        _carrito = carrito;
        _cotizacion = cotizacion;
        _clientes = clientes;
        _ubicacion = ubicacion;
    }

    public async Task<IActionResult> Index() => View(await ArmarAsync());

    public async Task<IActionResult> Cotizacion() => View(await ArmarAsync());

    [HttpPost]
    public async Task<IActionResult> Agregar([FromBody] AgregarCarritoRequest solicitud) =>
        Respuesta(await _carrito.AgregarAsync(HttpContext.Session, solicitud.Tipo, solicitud.Id, solicitud.Cantidad));

    [HttpPost]
    public async Task<IActionResult> Actualizar([FromBody] AgregarCarritoRequest solicitud) =>
        Respuesta(await _carrito.ActualizarAsync(HttpContext.Session, solicitud.Tipo, solicitud.Id, solicitud.Cantidad));

    [HttpPost]
    public IActionResult Quitar([FromBody] AgregarCarritoRequest solicitud) =>
        Respuesta(_carrito.Quitar(HttpContext.Session, solicitud.Tipo, solicitud.Id));

    [HttpPost]
    public IActionResult Vaciar()
    {
        _carrito.Vaciar(HttpContext.Session);
        return Json(new { ok = true, mensaje = "Carrito vaciado.", cantidad = 0 });
    }

    [HttpPost]
    public IActionResult QuitarTecnico()
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        carrito.IdTecnico = null;
        carrito.NombreTecnico = carrito.Fecha = carrito.Hora = null;
        _carrito.Guardar(HttpContext.Session, carrito);
        return Respuesta(new ResultadoOperacion(true, "Técnico quitado del carrito."));
    }

    [HttpPost]
    public async Task<IActionResult> SeleccionarTecnico([FromBody] SeleccionarTecnicoRequest solicitud)
    {
        var resultado = await _carrito.SeleccionarTecnicoAsync(HttpContext.Session, solicitud.IdTecnico, solicitud.Fecha, solicitud.Hora);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, url = resultado.Ok ? Url.Action("Index", "Carrito") : null });
    }

    public IActionResult Estado()
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        return Json(new { carrito.IdTecnico, carrito.NombreTecnico, carrito.Fecha, carrito.Hora, cantidad = carrito.TotalItems });
    }

    public async Task<IActionResult> Resumen()
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        if (carrito.Items.Count == 0) return Json(new { cantidad = 0, total = 0m, items = Array.Empty<object>() });
        var cotizacion = await _cotizacion.CalcularAsync(carrito, null);
        var items = cotizacion.Servicios.Select(s => new { tipo = "S", id = s.IdServicio, nombre = s.Nombre, cantidad = s.Cantidad, subtotal = s.Subtotal, activo = s.Activo })
            .Concat(cotizacion.Materiales.Select(m => new { tipo = "M", id = m.IdMaterial, nombre = m.Nombre, cantidad = m.Cantidad, subtotal = m.Subtotal, activo = m.Activo }));
        return Json(new { cantidad = carrito.TotalItems, total = cotizacion.Subtotal, items });
    }

    [HttpPost]
    public async Task<IActionResult> Cotizar([FromBody] CotizarRequest solicitud) =>
        Json(await _cotizacion.CalcularAsync(_carrito.Obtener(HttpContext.Session), solicitud.IdDistrito));

    private IActionResult Respuesta(ResultadoOperacion resultado)
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        return Json(new { ok = resultado.Ok, mensaje = resultado.Mensaje, cantidad = carrito.TotalItems });
    }

    private async Task<CarritoVM> ArmarAsync()
    {
        var carrito = _carrito.Obtener(HttpContext.Session);
        var distritos = await _ubicacion.DistritosComboAsync(null, true);
        var cliente = await _clientes.ObtenerAsync(IdCliente);
        var idDistrito = cliente is not null && distritos.Any(d => d.IdDistrito == cliente.IdDistrito) ? cliente.IdDistrito : distritos.FirstOrDefault()?.IdDistrito;
        var cotizacion = await _cotizacion.CalcularAsync(carrito, idDistrito);
        return new CarritoVM { Carrito = carrito, Cotizacion = cotizacion, IdDistrito = idDistrito, Distritos = distritos };
    }
}
