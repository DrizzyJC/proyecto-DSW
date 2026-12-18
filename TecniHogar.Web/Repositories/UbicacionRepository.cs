using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IUbicacionRepository
{
    Task<List<DepartamentoFila>> DepartamentosAsync();
    Task<List<ProvinciaFila>> ProvinciasAsync(string? idDepartamento);
    Task<List<DistritoFila>> DistritosComboAsync(string? idProvincia, bool soloCobertura);
    Task<Paginado<DistritoFila>> ListarAsync(string? buscar, string? idProvincia, bool? esCobertura, bool? estado, int pagina, int tam);
    Task<DistritoFila?> ObtenerAsync(string idDistrito);
    Task<ResultadoOperacion> InsertarAsync(DistritoFila d);
    Task<ResultadoOperacion> ActualizarAsync(DistritoFila d);
    Task<ResultadoOperacion> CambiarCoberturaAsync(string idDistrito, bool? esCobertura, bool? estado);
}

public class UbicacionRepository : BaseRepository, IUbicacionRepository
{
    public UbicacionRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<List<DepartamentoFila>> DepartamentosAsync() => ConsultarAsync<DepartamentoFila>("usp_Departamento_Listar");

    public Task<List<ProvinciaFila>> ProvinciasAsync(string? idDepartamento) =>
        ConsultarAsync<ProvinciaFila>("usp_Provincia_Listar", PTexto("@IdDepartamento", idDepartamento));

    public Task<List<DistritoFila>> DistritosComboAsync(string? idProvincia, bool soloCobertura) =>
        ConsultarAsync<DistritoFila>("usp_Distrito_Combo", PTexto("@IdProvincia", idProvincia), P("@SoloCobertura", soloCobertura));

    public Task<Paginado<DistritoFila>> ListarAsync(string? buscar, string? idProvincia, bool? esCobertura, bool? estado, int pagina, int tam) =>
        PaginarAsync<DistritoFila>("usp_Distrito_Listar", pagina, tam,
            PTexto("@Buscar", buscar), PTexto("@IdProvincia", idProvincia), P("@EsCobertura", esCobertura), P("@Estado", estado),
            P("@Pagina", pagina), P("@Tam", tam));

    public Task<DistritoFila?> ObtenerAsync(string idDistrito) =>
        ConsultarUnoAsync<DistritoFila>("usp_Distrito_Obtener", P("@IdDistrito", idDistrito));

    public Task<ResultadoOperacion> InsertarAsync(DistritoFila d) =>
        EjecutarOkAsync("usp_Distrito_Insertar", null,
            P("@IdDistrito", d.IdDistrito.Trim()), P("@IdProvincia", d.IdProvincia), P("@Nombre", d.Nombre.Trim()),
            PCoordenada("@Latitud", d.Latitud), PCoordenada("@Longitud", d.Longitud),
            PDecimal("@CargoDesplazamiento", d.CargoDesplazamiento, 8, 2), P("@EsCobertura", d.EsCobertura));

    public Task<ResultadoOperacion> ActualizarAsync(DistritoFila d) =>
        EjecutarOkAsync("usp_Distrito_Actualizar", null,
            P("@IdDistrito", d.IdDistrito), P("@Nombre", d.Nombre.Trim()),
            PCoordenada("@Latitud", d.Latitud), PCoordenada("@Longitud", d.Longitud),
            PDecimal("@CargoDesplazamiento", d.CargoDesplazamiento, 8, 2));

    public Task<ResultadoOperacion> CambiarCoberturaAsync(string idDistrito, bool? esCobertura, bool? estado) =>
        EjecutarOkAsync("usp_Distrito_CambiarCobertura", null,
            P("@IdDistrito", idDistrito), P("@EsCobertura", esCobertura), P("@Estado", estado));
}
