using System.Data;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IPostventaRepository
{
    Task<ResultadoOperacion> CalificarAsync(int idReserva, int idCliente, int puntuacion, string? comentario);
    Task<Paginado<CalificacionFila>> ListarCalificacionesAsync(int idTecnico, int pagina, int tam);
    Task<ResultadoOperacion> RegistrarReclamoAsync(int idCliente, ReclamoRequest r);
    Task<Paginado<ReclamoFila>> ListarReclamosPorClienteAsync(int idCliente, int pagina, int tam);
    Task<Paginado<ReclamoFila>> ListarReclamosAsync(string? estado, string? tipo, string? buscar, int pagina, int tam);
    Task<ReclamoFila?> ObtenerReclamoAsync(int idReclamo);
    Task<ResultadoOperacion> ResponderReclamoAsync(int idReclamo, int idAdmin, string estado, string? respuesta);
}

public class PostventaRepository : BaseRepository, IPostventaRepository
{
    public PostventaRepository(IConfiguration configuracion) : base(configuracion) { }

    public async Task<ResultadoOperacion> CalificarAsync(int idReserva, int idCliente, int puntuacion, string? comentario)
    {
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Calificacion_Registrar", new[]
        {
            P("@IdReserva", idReserva), P("@IdCliente", idCliente), P("@Puntuacion", (byte)puntuacion), PTexto("@Comentario", comentario), mensaje
        });
        var texto = mensaje.Value as string ?? string.Empty;
        return new ResultadoOperacion(texto.StartsWith("Gracias", StringComparison.Ordinal), texto, idReserva);
    }

    public Task<Paginado<CalificacionFila>> ListarCalificacionesAsync(int idTecnico, int pagina, int tam) =>
        PaginarAsync<CalificacionFila>("usp_Calificacion_ListarPorTecnico", pagina, tam,
            P("@IdTecnico", idTecnico), P("@Pagina", pagina), P("@Tam", tam));

    public Task<ResultadoOperacion> RegistrarReclamoAsync(int idCliente, ReclamoRequest r) =>
        EjecutarOkAsync("usp_Reclamo_Registrar", "@IdReclamo",
            P("@IdReserva", r.IdReserva), P("@IdCliente", idCliente), P("@Tipo", r.Tipo), P("@Detalle", r.Detalle.Trim()),
            P("@PedidoConsumidor", r.PedidoConsumidor.Trim()), P("@AceptaDatos", r.AceptaDatos));

    public Task<Paginado<ReclamoFila>> ListarReclamosPorClienteAsync(int idCliente, int pagina, int tam) =>
        PaginarAsync<ReclamoFila>("usp_Reclamo_ListarPorCliente", pagina, tam,
            P("@IdCliente", idCliente), P("@Pagina", pagina), P("@Tam", tam));

    public Task<Paginado<ReclamoFila>> ListarReclamosAsync(string? estado, string? tipo, string? buscar, int pagina, int tam) =>
        PaginarAsync<ReclamoFila>("usp_Reclamo_Listar", pagina, tam,
            PTexto("@Estado", estado), PTexto("@Tipo", tipo), PTexto("@Buscar", buscar), P("@Pagina", pagina), P("@Tam", tam));

    public Task<ReclamoFila?> ObtenerReclamoAsync(int idReclamo) =>
        ConsultarUnoAsync<ReclamoFila>("usp_Reclamo_Obtener", P("@IdReclamo", idReclamo));

    public Task<ResultadoOperacion> ResponderReclamoAsync(int idReclamo, int idAdmin, string estado, string? respuesta) =>
        EjecutarOkAsync("usp_Reclamo_Responder", null,
            P("@IdReclamo", idReclamo), P("@IdAdmin", idAdmin), P("@Estado", estado), PTexto("@Respuesta", respuesta));
}
