using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface ITecnicoRepository
{
    Task<Paginado<TecnicoFila>> ListarAsync(string? buscar, string? estadoVerificacion, string? estado, int pagina, int tam);
    Task<TecnicoFila?> ObtenerAsync(int idTecnico);
    Task<ResultadoOperacion> InsertarAsync(TecnicoFila t, byte[] hash, byte[] sal);
    Task<ResultadoOperacion> ActualizarAsync(TecnicoFila t, bool administrador);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idTecnico, bool activo);
    Task<Paginado<TecnicoBusqueda>> BuscarAsync(BusquedaTecnicoFiltro filtro);
    Task<TecnicoPerfil?> ObtenerPerfilAsync(int idTecnico, bool soloVisible);
    Task<List<HorarioLibre>> HorariosLibresAsync(int idTecnico, DateTime fecha, int duracionMinutos);
    Task<ResultadoOperacion> VerificarAsync(int idTecnico, string resultado, string? observacion, int idAdmin);
}

public class TecnicoRepository : BaseRepository, ITecnicoRepository
{
    public TecnicoRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Paginado<TecnicoFila>> ListarAsync(string? buscar, string? estadoVerificacion, string? estado, int pagina, int tam) =>
        PaginarAsync<TecnicoFila>("usp_Tecnico_Listar", pagina, tam,
            PTexto("@Buscar", buscar), PTexto("@EstadoVerificacion", estadoVerificacion), PTexto("@Estado", estado),
            P("@Pagina", pagina), P("@Tam", tam));

    public Task<TecnicoFila?> ObtenerAsync(int idTecnico) =>
        ConsultarUnoAsync<TecnicoFila>("usp_Tecnico_Obtener", P("@IdTecnico", idTecnico));

    public Task<ResultadoOperacion> InsertarAsync(TecnicoFila t, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Tecnico_Insertar", "@IdTecnico",
            P("@Correo", t.Correo.Trim().ToLowerInvariant()), P("@ClaveHash", hash), P("@ClaveSalt", sal),
            P("@Nombres", t.Nombres.Trim()), P("@Apellidos", t.Apellidos.Trim()), P("@TipoDocumento", t.TipoDocumento),
            P("@NumeroDocumento", t.NumeroDocumento.Trim()), P("@Telefono", t.Telefono),
            P("@AniosExperiencia", (byte)t.AniosExperiencia), P("@Descripcion", (t.Descripcion ?? string.Empty).Trim()),
            P("@Especialidades", t.IdsEspecialidad ?? string.Empty), P("@Distritos", t.IdsDistrito ?? string.Empty),
            PCoordenada("@Latitud", t.Latitud), PCoordenada("@Longitud", t.Longitud));

    public Task<ResultadoOperacion> ActualizarAsync(TecnicoFila t, bool administrador) =>
        EjecutarOkAsync("usp_Tecnico_Actualizar", null,
            P("@IdTecnico", t.IdTecnico), P("@AniosExperiencia", (byte)t.AniosExperiencia),
            P("@Descripcion", (t.Descripcion ?? string.Empty).Trim()), PTexto("@Telefono", t.Telefono),
            P("@Especialidades", t.IdsEspecialidad), P("@Distritos", t.IdsDistrito),
            PCoordenada("@Latitud", t.Latitud), PCoordenada("@Longitud", t.Longitud), PTexto("@FotoRuta", t.FotoRuta),
            PTexto("@Correo", administrador ? t.Correo.ToLowerInvariant() : null),
            PTexto("@Nombres", administrador ? t.Nombres : null), PTexto("@Apellidos", administrador ? t.Apellidos : null),
            PTexto("@TipoDocumento", administrador ? t.TipoDocumento : null),
            PTexto("@NumeroDocumento", administrador ? t.NumeroDocumento : null), P("@Estricto", administrador));

    public Task<ResultadoOperacion> CambiarEstadoAsync(int idTecnico, bool activo) =>
        EjecutarOkAsync("usp_Tecnico_CambiarEstado", null, P("@IdTecnico", idTecnico), P("@Activo", activo));

    public Task<Paginado<TecnicoBusqueda>> BuscarAsync(BusquedaTecnicoFiltro f) =>
        PaginarAsync<TecnicoBusqueda>("usp_Tecnico_Buscar", f.Pagina, f.Tam,
            P("@IdEspecialidad", f.IdEspecialidad), PTexto("@IdDistrito", f.IdDistrito), PDecimal("@PuntajeMin", f.PuntajeMin, 3, 2),
            P("@Fecha", f.Fecha?.Date), PCoordenada("@Lat", f.Lat), PCoordenada("@Lng", f.Lng),
            P("@Orden", f.Orden), P("@Pagina", f.Pagina), P("@Tam", f.Tam));

    public Task<TecnicoPerfil?> ObtenerPerfilAsync(int idTecnico, bool soloVisible) =>
        LeerVariosAsync<TecnicoPerfil?>("usp_Tecnico_ObtenerPerfil", async lector =>
        {
            var perfil = (await LeerListaAsync<TecnicoPerfil>(lector)).FirstOrDefault();
            if (perfil is null) return null;
            await lector.NextResultAsync();
            perfil.Especialidades = await LeerListaAsync<EspecialidadFila>(lector);
            await lector.NextResultAsync();
            perfil.Distritos = await LeerListaAsync<DistritoFila>(lector);
            return perfil;
        }, P("@IdTecnico", idTecnico), P("@SoloVisible", soloVisible));

    public Task<List<HorarioLibre>> HorariosLibresAsync(int idTecnico, DateTime fecha, int duracionMinutos) =>
        ConsultarAsync<HorarioLibre>("usp_Tecnico_HorariosLibres",
            P("@IdTecnico", idTecnico), P("@Fecha", fecha.Date), P("@DuracionMin", duracionMinutos));

    public Task<ResultadoOperacion> VerificarAsync(int idTecnico, string resultado, string? observacion, int idAdmin) =>
        EjecutarOkAsync("usp_Tecnico_Verificar", null,
            P("@IdTecnico", idTecnico), P("@Resultado", resultado), PTexto("@Observacion", observacion), P("@IdAdmin", idAdmin));
}
