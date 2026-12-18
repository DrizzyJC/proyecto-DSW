using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IEspecialidadRepository
{
    Task<Paginado<EspecialidadFila>> ListarAsync(string? buscar, bool? estado, int pagina, int tam);
    Task<EspecialidadFila?> ObtenerAsync(int idEspecialidad);
    Task<ResultadoOperacion> InsertarAsync(EspecialidadFila e);
    Task<ResultadoOperacion> ActualizarAsync(EspecialidadFila e);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idEspecialidad, bool estado);
    Task<List<EspecialidadFila>> ComboAsync();
}

public class EspecialidadRepository : BaseRepository, IEspecialidadRepository
{
    public EspecialidadRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Paginado<EspecialidadFila>> ListarAsync(string? buscar, bool? estado, int pagina, int tam) =>
        PaginarAsync<EspecialidadFila>("usp_Especialidad_Listar", pagina, tam,
            PTexto("@Buscar", buscar), P("@Estado", estado), P("@Pagina", pagina), P("@Tam", tam));

    public Task<EspecialidadFila?> ObtenerAsync(int idEspecialidad) =>
        ConsultarUnoAsync<EspecialidadFila>("usp_Especialidad_Obtener", P("@IdEspecialidad", idEspecialidad));

    public Task<ResultadoOperacion> InsertarAsync(EspecialidadFila e) =>
        EjecutarOkAsync("usp_Especialidad_Insertar", "@IdEspecialidad",
            P("@Nombre", e.Nombre.Trim()), PTexto("@Descripcion", e.Descripcion), PTexto("@Icono", e.Icono));

    public Task<ResultadoOperacion> ActualizarAsync(EspecialidadFila e) =>
        EjecutarOkAsync("usp_Especialidad_Actualizar", null,
            P("@IdEspecialidad", e.IdEspecialidad), P("@Nombre", e.Nombre.Trim()), PTexto("@Descripcion", e.Descripcion), PTexto("@Icono", e.Icono));

    public Task<ResultadoOperacion> CambiarEstadoAsync(int idEspecialidad, bool estado) =>
        EjecutarOkAsync("usp_Especialidad_CambiarEstado", null, P("@IdEspecialidad", idEspecialidad), P("@Estado", estado));

    public Task<List<EspecialidadFila>> ComboAsync() => ConsultarAsync<EspecialidadFila>("usp_Especialidad_Combo");
}
