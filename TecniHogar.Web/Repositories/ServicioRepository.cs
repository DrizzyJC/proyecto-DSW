using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IServicioRepository
{
    Task<Paginado<ServicioFila>> ListarAsync(string? buscar, int? idEspecialidad, bool? estado, int pagina, int tam);
    Task<ServicioFila?> ObtenerAsync(int idServicio);
    Task<ResultadoOperacion> InsertarAsync(ServicioFila s);
    Task<ResultadoOperacion> ActualizarAsync(ServicioFila s);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idServicio, bool estado);
    Task<Paginado<ServicioFila>> CatalogoAsync(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string orden, int pagina, int tam);
}

public class ServicioRepository : BaseRepository, IServicioRepository
{
    public ServicioRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Paginado<ServicioFila>> ListarAsync(string? buscar, int? idEspecialidad, bool? estado, int pagina, int tam) =>
        PaginarAsync<ServicioFila>("usp_Servicio_Listar", pagina, tam,
            PTexto("@Buscar", buscar), P("@IdEspecialidad", idEspecialidad), P("@Estado", estado), P("@Pagina", pagina), P("@Tam", tam));

    public Task<ServicioFila?> ObtenerAsync(int idServicio) =>
        ConsultarUnoAsync<ServicioFila>("usp_Servicio_Obtener", P("@IdServicio", idServicio));

    public Task<ResultadoOperacion> InsertarAsync(ServicioFila s) =>
        EjecutarOkAsync("usp_Servicio_Insertar", "@IdServicio",
            P("@IdEspecialidad", s.IdEspecialidad), P("@Nombre", s.Nombre.Trim()), PTexto("@Descripcion", s.Descripcion),
            PDecimal("@PrecioBase", s.PrecioBase), P("@DuracionMinutos", (short)s.DuracionMinutos));

    public Task<ResultadoOperacion> ActualizarAsync(ServicioFila s) =>
        EjecutarOkAsync("usp_Servicio_Actualizar", null,
            P("@IdServicio", s.IdServicio), P("@IdEspecialidad", s.IdEspecialidad), P("@Nombre", s.Nombre.Trim()),
            PTexto("@Descripcion", s.Descripcion), PDecimal("@PrecioBase", s.PrecioBase), P("@DuracionMinutos", (short)s.DuracionMinutos));

    public Task<ResultadoOperacion> CambiarEstadoAsync(int idServicio, bool estado) =>
        EjecutarOkAsync("usp_Servicio_CambiarEstado", null, P("@IdServicio", idServicio), P("@Estado", estado));

    public Task<Paginado<ServicioFila>> CatalogoAsync(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string orden, int pagina, int tam) =>
        PaginarAsync<ServicioFila>("usp_Servicio_Catalogo", pagina, tam,
            PTexto("@Buscar", buscar), P("@IdEspecialidad", idEspecialidad), PDecimal("@PrecioMin", precioMin), PDecimal("@PrecioMax", precioMax),
            P("@Orden", orden), P("@Pagina", pagina), P("@Tam", tam));
}
