using Microsoft.Data.SqlClient;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IReporteRepository
{
    Task<ResultadoReporte> EjecutarReporteAsync(string procedimiento, params SqlParameter[] parametros);
}

public class ReporteRepository : BaseRepository, IReporteRepository
{
    public ReporteRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<ResultadoReporte> EjecutarReporteAsync(string procedimiento, params SqlParameter[] parametros) =>
        LeerVariosAsync<ResultadoReporte>(procedimiento, async lector =>
        {
            var resultado = new ResultadoReporte();
            while (await lector.ReadAsync())
            {
                if (resultado.Filas.Count == 0)
                {
                    resultado.Total = Mapeo.LeerTotal(lector);
                    for (var i = 0; i < lector.FieldCount; i++)
                        if (lector.GetName(i).Equals("MontoTotal", StringComparison.OrdinalIgnoreCase) && !lector.IsDBNull(i))
                            resultado.MontoTotal = Convert.ToDecimal(lector.GetValue(i), System.Globalization.CultureInfo.InvariantCulture);
                }
                resultado.Filas.Add(Mapeo.LeerDiccionario(lector));
            }
            return resultado;
        }, parametros);
}
