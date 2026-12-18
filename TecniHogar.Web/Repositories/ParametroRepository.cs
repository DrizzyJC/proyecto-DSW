using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IParametroRepository
{
    Task<string?> ObtenerAsync(string clave);
    Task<List<ParametroFila>> ListarAsync();
    Task<ResultadoOperacion> ActualizarAsync(string clave, string valor);
}

public class ParametroRepository : BaseRepository, IParametroRepository
{
    public ParametroRepository(IConfiguration configuracion) : base(configuracion) { }

    public async Task<string?> ObtenerAsync(string clave) =>
        Convert.ToString(await EscalarAsync("usp_Parametro_Obtener", P("@Clave", clave)));

    public Task<List<ParametroFila>> ListarAsync() => ConsultarAsync<ParametroFila>("usp_Parametro_Listar");

    public Task<ResultadoOperacion> ActualizarAsync(string clave, string valor) =>
        EjecutarOkAsync("usp_Parametro_Actualizar", null, P("@Clave", clave), P("@Valor", valor));
}
