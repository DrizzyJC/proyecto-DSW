using System.Globalization;
using System.Security.Claims;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface IReservaService
{
    Task<ResultadoReserva> RegistrarAsync(int idCliente, int idUsuario, ConfirmarReservaRequest req, ResultadoPago pago, Cotizacion cotizacion);
    Task<RespuestaSolicitud> ResponderAsync(int idReserva, int idTecnico, bool acepta, string? motivo);
    Task<ResultadoOperacion> IniciarAsync(int idReserva, int idTecnico);
    Task<ResultadoFinalizacion> FinalizarAsync(int idReserva, int idTecnico, decimal costoFinal, string? detalle);
    Task<ResultadoOperacion> CancelarAsync(ClaimsPrincipal usuario, int idReserva, string? motivo);
    Task<ResultadoOperacion> PagarSaldoAsync(ClaimsPrincipal usuario, CobroRequest solicitud);
    Task<ResultadoOperacion> CalificarAsync(int idCliente, CalificarRequest solicitud);
    Task<decimal> CalcularReembolsoAsync(ReservaDetalle detalle, bool esCliente);
    Task<ReservaDetalle?> ObtenerDetalleAsync(int idReserva);
    Task<Paginado<ReservaFila>> ListarPorClienteAsync(int idCliente, FiltroReservas filtro);
    Task<Paginado<ReservaFila>> ListarPorTecnicoAsync(int idTecnico, FiltroReservas filtro);
    Task<Paginado<ReservaFila>> ListarAsync(FiltroReservas filtro);
}

public class ReservaService : IReservaService
{
    private static readonly HashSet<string> MetodosCliente = new(StringComparer.Ordinal) { "TARJETA", "YAPE", "PLIN" };
    private static readonly HashSet<string> MetodosTecnico = new(StringComparer.Ordinal) { "EFECTIVO", "YAPE", "PLIN" };

    private readonly IReservaRepository _reservas;
    private readonly IPagoRepository _pagos;
    private readonly IPostventaRepository _postventa;
    private readonly IParametroRepository _parametros;
    private readonly IPagoService _pasarela;

    public ReservaService(IReservaRepository reservas, IPagoRepository pagos, IPostventaRepository postventa,
        IParametroRepository parametros, IPagoService pasarela)
    {
        _reservas = reservas;
        _pagos = pagos;
        _postventa = postventa;
        _parametros = parametros;
        _pasarela = pasarela;
    }

    public async Task<ResultadoReserva> RegistrarAsync(int idCliente, int idUsuario, ConfirmarReservaRequest req, ResultadoPago pago, Cotizacion cotizacion)
    {
        if (!DateTime.TryParseExact(req.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            return new ResultadoReserva(0, null, "La fecha del servicio no es válida.");
        if (!TimeSpan.TryParseExact(req.Hora, @"hh\:mm", CultureInfo.InvariantCulture, out var hora))
            return new ResultadoReserva(0, null, "La hora del servicio no es válida.");
        if (string.IsNullOrWhiteSpace(req.Direccion))
            return new ResultadoReserva(0, null, "Ingresa la dirección del servicio.");
        var dto = new ReservaDto
        {
            IdCliente = idCliente,
            IdUsuario = idUsuario,
            IdTecnico = req.IdTecnico,
            Fecha = fecha,
            HoraInicio = hora,
            DireccionServicio = req.Direccion.Trim(),
            IdDistrito = req.IdDistrito,
            Referencia = req.Referencia,
            Latitud = req.Latitud,
            Longitud = req.Longitud,
            Observaciones = req.Observaciones,
            Metodo = pago.Metodo,
            NumeroOperacion = pago.NumeroOperacion,
            UltimosDigitos = pago.UltimosDigitos,
            Servicios = cotizacion.Servicios.Where(s => s.Activo).Select(s => new ItemDto { Id = s.IdServicio, Cantidad = s.Cantidad }).ToList(),
            Materiales = cotizacion.Materiales.Where(m => m.Activo).Select(m => new ItemDto { Id = m.IdMaterial, Cantidad = m.Cantidad }).ToList()
        };
        return await _reservas.RegistrarAsync(dto);
    }

    public Task<RespuestaSolicitud> ResponderAsync(int idReserva, int idTecnico, bool acepta, string? motivo) =>
        _reservas.ResponderAsync(idReserva, idTecnico, acepta, motivo);

    public Task<ResultadoOperacion> IniciarAsync(int idReserva, int idTecnico) => _reservas.IniciarAsync(idReserva, idTecnico);

    public Task<ResultadoFinalizacion> FinalizarAsync(int idReserva, int idTecnico, decimal costoFinal, string? detalle)
    {
        if (costoFinal <= 0) return Task.FromResult(new ResultadoFinalizacion(false, "Ingresa el costo final del servicio.", 0));
        return _reservas.FinalizarAsync(idReserva, idTecnico, costoFinal, detalle);
    }

    public async Task<ResultadoOperacion> CancelarAsync(ClaimsPrincipal usuario, int idReserva, string? motivo)
    {
        var detalle = await _reservas.ObtenerDetalleAsync(idReserva);
        if (detalle is null) return new ResultadoOperacion(false, "La reserva no existe.");
        var esCliente = usuario.IsInRole(Roles.Cliente);
        if (esCliente && detalle.IdCliente != usuario.ObtenerIdCliente())
            return new ResultadoOperacion(false, "No tienes permiso para cancelar esta reserva.");
        if (!esCliente && !usuario.IsInRole(Roles.Administrador))
            return new ResultadoOperacion(false, "No tienes permiso para cancelar esta reserva.");
        if (!esCliente && string.IsNullOrWhiteSpace(motivo))
            return new ResultadoOperacion(false, "Debes indicar el motivo de la cancelación.");
        return await _reservas.CerrarAsync(idReserva, "CANCELADA", usuario.ObtenerIdUsuario(), motivo, esCliente);
    }

    public async Task<ResultadoOperacion> PagarSaldoAsync(ClaimsPrincipal usuario, CobroRequest solicitud)
    {
        var detalle = await _reservas.ObtenerDetalleAsync(solicitud.IdReserva);
        if (detalle is null) return new ResultadoOperacion(false, "La reserva no existe.");
        var esCliente = usuario.IsInRole(Roles.Cliente);
        var esTecnico = usuario.IsInRole(Roles.Tecnico);
        if (!(esCliente && detalle.IdCliente == usuario.ObtenerIdCliente()) && !(esTecnico && detalle.IdTecnico == usuario.ObtenerIdTecnico()))
            return new ResultadoOperacion(false, "No tienes permiso para registrar este pago.");
        if (detalle.IdEstado == 5) return new ResultadoOperacion(false, "El saldo de esta reserva ya fue pagado.");
        if (detalle.IdEstado != 4) return new ResultadoOperacion(false, "La reserva no está pendiente de pago del saldo.");

        var saldo = detalle.Saldo ?? 0m;
        var metodo = solicitud.Metodo?.Trim().ToUpperInvariant() ?? string.Empty;
        if (saldo <= 0)
            return await _pagos.RegistrarSaldoAsync(solicitud.IdReserva, usuario.ObtenerIdUsuario(), "EFECTIVO", null, null);

        if (esCliente)
        {
            if (!MetodosCliente.Contains(metodo)) return new ResultadoOperacion(false, "Selecciona un método de pago válido (tarjeta, Yape o Plin).");
            var autorizacion = await _pasarela.AutorizarSaldoAsync(saldo, metodo, solicitud.UltimosDigitos);
            if (!autorizacion.Aprobado) return new ResultadoOperacion(false, autorizacion.Mensaje);
            return await _pagos.RegistrarSaldoAsync(solicitud.IdReserva, usuario.ObtenerIdUsuario(), autorizacion.Metodo,
                autorizacion.NumeroOperacion, autorizacion.UltimosDigitos);
        }

        if (!MetodosTecnico.Contains(metodo)) return new ResultadoOperacion(false, "Selecciona efectivo, Yape o Plin.");
        if (metodo != "EFECTIVO" && string.IsNullOrWhiteSpace(solicitud.NumeroOperacion))
            return new ResultadoOperacion(false, "Ingresa el número de operación del pago.");
        var digitos = string.IsNullOrWhiteSpace(solicitud.UltimosDigitos) ? null : solicitud.UltimosDigitos.Trim();
        if (digitos is not null && (digitos.Length != 4 || !digitos.All(char.IsDigit)))
            return new ResultadoOperacion(false, "Los últimos dígitos deben ser cuatro números.");
        return await _pagos.RegistrarSaldoAsync(solicitud.IdReserva, usuario.ObtenerIdUsuario(), metodo,
            string.IsNullOrWhiteSpace(solicitud.NumeroOperacion) ? null : solicitud.NumeroOperacion.Trim(), digitos);
    }

    public Task<ResultadoOperacion> CalificarAsync(int idCliente, CalificarRequest solicitud)
    {
        if (solicitud.Puntuacion is < 1 or > 5)
            return Task.FromResult(new ResultadoOperacion(false, "El puntaje debe estar entre 1 y 5 estrellas."));
        if (solicitud.Comentario is { Length: > 500 })
            return Task.FromResult(new ResultadoOperacion(false, "El comentario no puede superar los 500 caracteres."));
        return _postventa.CalificarAsync(solicitud.IdReserva, idCliente, solicitud.Puntuacion, solicitud.Comentario);
    }

    public async Task<decimal> CalcularReembolsoAsync(ReservaDetalle detalle, bool esCliente)
    {
        if (!esCliente || detalle.IdEstado == 1) return detalle.AnticipoNeto;
        if (detalle.IdEstado != 2) return 0m;
        var horasMinimas = int.TryParse(await _parametros.ObtenerAsync("HORAS_CANCELACION"), out var horas) ? horas : 24;
        var inicio = detalle.Fecha.Date + detalle.HoraInicio;
        return inicio - DateTime.Now >= TimeSpan.FromHours(horasMinimas) ? detalle.AnticipoNeto : 0m;
    }

    public Task<ReservaDetalle?> ObtenerDetalleAsync(int idReserva) => _reservas.ObtenerDetalleAsync(idReserva);

    public Task<Paginado<ReservaFila>> ListarPorClienteAsync(int idCliente, FiltroReservas filtro) =>
        _reservas.ListarPorClienteAsync(idCliente, filtro);

    public Task<Paginado<ReservaFila>> ListarPorTecnicoAsync(int idTecnico, FiltroReservas filtro) =>
        _reservas.ListarPorTecnicoAsync(idTecnico, filtro);

    public Task<Paginado<ReservaFila>> ListarAsync(FiltroReservas filtro) => _reservas.ListarAsync(filtro);

    public static bool PuedeVer(ReservaDetalle detalle, ClaimsPrincipal usuario) =>
        usuario.IsInRole(Roles.Administrador)
        || (usuario.IsInRole(Roles.Cliente) && detalle.IdCliente == usuario.ObtenerIdCliente())
        || (usuario.IsInRole(Roles.Tecnico) && detalle.IdTecnico == usuario.ObtenerIdTecnico());
}
