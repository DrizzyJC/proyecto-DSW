using System.Data;
using Microsoft.Data.SqlClient;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public record RespuestaSolicitud(bool Ok, string Mensaje, string? NuevoEstado);

public record ResultadoFinalizacion(bool Ok, string Mensaje, decimal Saldo);

public class FiltroReservas
{
    public string? Buscar { get; set; }
    public string? Estados { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int? IdEspecialidad { get; set; }
    public int? IdTecnico { get; set; }
    public int? IdCliente { get; set; }
    public string? IdDistrito { get; set; }
    public bool Ascendente { get; set; }
    public int Pagina { get; set; } = 1;
    public int Tam { get; set; } = 10;
}

public interface IReservaRepository
{
    Task<ResultadoReserva> RegistrarAsync(ReservaDto d);
    Task<RespuestaSolicitud> ResponderAsync(int idReserva, int idTecnico, bool acepta, string? motivo);
    Task<ResultadoOperacion> IniciarAsync(int idReserva, int idTecnico);
    Task<ResultadoOperacion> CerrarAsync(int idReserva, string nuevoEstado, int? idUsuario, string? motivo, bool esCliente);
    Task<ResultadoFinalizacion> FinalizarAsync(int idReserva, int idTecnico, decimal costoFinal, string? detalle);
    Task<Paginado<ReservaFila>> ListarPorClienteAsync(int idCliente, FiltroReservas filtro);
    Task<Paginado<ReservaFila>> ListarPorTecnicoAsync(int idTecnico, FiltroReservas filtro);
    Task<Paginado<ReservaFila>> ListarAsync(FiltroReservas filtro);
    Task<ReservaDetalle?> ObtenerDetalleAsync(int idReserva);
    Task<ReservaRepetir?> ObtenerParaRepetirAsync(int idReserva, int idCliente);
    Task VencerPendientesAsync();
}

public class ReservaRepository : BaseRepository, IReservaRepository
{
    public ReservaRepository(IConfiguration configuracion) : base(configuracion) { }

    public async Task<ResultadoReserva> RegistrarAsync(ReservaDto d)
    {
        var id = Salida("@IdReserva", SqlDbType.Int);
        var numero = Salida("@NumeroReserva", SqlDbType.VarChar, 20);
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Reserva_Registrar", new[]
        {
            P("@IdCliente", d.IdCliente), P("@IdTecnico", d.IdTecnico), P("@Fecha", d.Fecha.Date), P("@HoraInicio", d.HoraInicio),
            P("@DireccionServicio", d.DireccionServicio), P("@IdDistrito", d.IdDistrito), PTexto("@Referencia", d.Referencia),
            PCoordenada("@Latitud", d.Latitud), PCoordenada("@Longitud", d.Longitud), PTexto("@Observaciones", d.Observaciones),
            PTabla("@Servicios", "dbo.TipoItemServicio", TablaItems("IdServicio", d.Servicios, typeof(short))),
            PTabla("@Materiales", "dbo.TipoItemMaterial", TablaItems("IdMaterial", d.Materiales, typeof(int))),
            P("@Metodo", d.Metodo), P("@NumeroOperacion", d.NumeroOperacion), PTexto("@UltimosDigitos", d.UltimosDigitos),
            P("@IdUsuario", d.IdUsuario), id, numero, mensaje
        });
        return new ResultadoReserva(id.Value is int i ? i : 0, numero.Value as string, mensaje.Value as string ?? string.Empty);
    }

    public async Task<RespuestaSolicitud> ResponderAsync(int idReserva, int idTecnico, bool acepta, string? motivo)
    {
        var estado = Salida("@NuevoEstado", SqlDbType.VarChar, 15);
        var ok = Salida("@Ok", SqlDbType.Bit);
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Reserva_Responder", new[]
        {
            P("@IdReserva", idReserva), P("@IdTecnico", idTecnico), P("@Acepta", acepta), PTexto("@Motivo", motivo),
            estado, ok, mensaje
        });
        return new RespuestaSolicitud(ok.Value is bool b && b, mensaje.Value as string ?? string.Empty, estado.Value as string);
    }

    public Task<ResultadoOperacion> IniciarAsync(int idReserva, int idTecnico) =>
        EjecutarOkAsync("usp_Reserva_Iniciar", null, P("@IdReserva", idReserva), P("@IdTecnico", idTecnico));

    public async Task<ResultadoOperacion> CerrarAsync(int idReserva, string nuevoEstado, int? idUsuario, string? motivo, bool esCliente)
    {
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Reserva_Cerrar", new[]
        {
            P("@IdReserva", idReserva), P("@NuevoEstado", nuevoEstado), P("@IdUsuario", idUsuario), PTexto("@Motivo", motivo),
            P("@EsCliente", esCliente), mensaje
        });
        var texto = mensaje.Value as string ?? string.Empty;
        return new ResultadoOperacion(texto.StartsWith("Reserva ", StringComparison.Ordinal), texto, idReserva);
    }

    public async Task<ResultadoFinalizacion> FinalizarAsync(int idReserva, int idTecnico, decimal costoFinal, string? detalle)
    {
        var saldo = new SqlParameter("@Saldo", SqlDbType.Decimal) { Precision = 10, Scale = 2, Direction = ParameterDirection.Output };
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Reserva_Finalizar", new[]
        {
            P("@IdReserva", idReserva), P("@IdTecnico", idTecnico), PDecimal("@CostoFinal", costoFinal),
            PTexto("@DetalleCostoFinal", detalle), saldo, mensaje
        });
        var texto = mensaje.Value as string ?? string.Empty;
        return new ResultadoFinalizacion(texto == "Servicio finalizado.", texto, saldo.Value is decimal s ? s : 0m);
    }

    public Task<Paginado<ReservaFila>> ListarPorClienteAsync(int idCliente, FiltroReservas f) =>
        PaginarAsync<ReservaFila>("usp_Reserva_ListarPorCliente", f.Pagina, f.Tam,
            P("@IdCliente", idCliente), PTexto("@Estados", f.Estados), P("@Desde", f.Desde?.Date), P("@Hasta", f.Hasta?.Date),
            P("@IdEspecialidad", f.IdEspecialidad), P("@Pagina", f.Pagina), P("@Tam", f.Tam));

    public Task<Paginado<ReservaFila>> ListarPorTecnicoAsync(int idTecnico, FiltroReservas f) =>
        PaginarAsync<ReservaFila>("usp_Reserva_ListarPorTecnico", f.Pagina, f.Tam,
            P("@IdTecnico", idTecnico), PTexto("@Estados", f.Estados), P("@Desde", f.Desde?.Date), P("@Hasta", f.Hasta?.Date),
            P("@IdEspecialidad", f.IdEspecialidad), P("@Ascendente", f.Ascendente), P("@Pagina", f.Pagina), P("@Tam", f.Tam));

    public Task<Paginado<ReservaFila>> ListarAsync(FiltroReservas f) =>
        PaginarAsync<ReservaFila>("usp_Reserva_Listar", f.Pagina, f.Tam,
            PTexto("@Buscar", f.Buscar), PTexto("@Estados", f.Estados), P("@Desde", f.Desde?.Date), P("@Hasta", f.Hasta?.Date),
            P("@IdTecnico", f.IdTecnico), P("@IdCliente", f.IdCliente), P("@IdEspecialidad", f.IdEspecialidad),
            PTexto("@IdDistrito", f.IdDistrito), P("@Pagina", f.Pagina), P("@Tam", f.Tam));

    public Task<ReservaDetalle?> ObtenerDetalleAsync(int idReserva) =>
        LeerVariosAsync<ReservaDetalle?>("usp_Reserva_ObtenerDetalle", async lector =>
        {
            var detalle = (await LeerListaAsync<ReservaDetalle>(lector)).FirstOrDefault();
            if (detalle is null) return null;
            await lector.NextResultAsync();
            detalle.Servicios = await LeerListaAsync<LineaServicio>(lector);
            await lector.NextResultAsync();
            detalle.Materiales = await LeerListaAsync<LineaMaterial>(lector);
            await lector.NextResultAsync();
            detalle.Pagos = await LeerListaAsync<PagoFila>(lector);
            await lector.NextResultAsync();
            detalle.Historial = await LeerListaAsync<HistorialFila>(lector);
            return detalle;
        }, P("@IdReserva", idReserva));

    public Task<ReservaRepetir?> ObtenerParaRepetirAsync(int idReserva, int idCliente) =>
        LeerVariosAsync<ReservaRepetir?>("usp_Reserva_ObtenerParaRepetir", async lector =>
        {
            var datos = (await LeerListaAsync<ReservaRepetir>(lector)).FirstOrDefault();
            if (datos is null) return null;
            await lector.NextResultAsync();
            datos.Servicios = await LeerListaAsync<ItemRepetir>(lector);
            await lector.NextResultAsync();
            datos.Materiales = await LeerListaAsync<ItemRepetir>(lector);
            return datos;
        }, P("@IdReserva", idReserva), P("@IdCliente", idCliente));

    public Task VencerPendientesAsync() => EjecutarAsync("usp_Reserva_VencerPendientes", Array.Empty<SqlParameter>());
}
