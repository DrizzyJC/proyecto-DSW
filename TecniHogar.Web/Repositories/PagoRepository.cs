using System.Data;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IPagoRepository
{
    Task<ResultadoOperacion> RegistrarSaldoAsync(int idReserva, int idUsuario, string metodo, string? numeroOperacion, string? ultimosDigitos);
}

public class PagoRepository : BaseRepository, IPagoRepository
{
    public PagoRepository(IConfiguration configuracion) : base(configuracion) { }

    public async Task<ResultadoOperacion> RegistrarSaldoAsync(int idReserva, int idUsuario, string metodo, string? numeroOperacion, string? ultimosDigitos)
    {
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Pago_RegistrarSaldo", new[]
        {
            P("@IdReserva", idReserva), P("@IdUsuario", idUsuario), P("@Metodo", metodo),
            PTexto("@NumeroOperacion", numeroOperacion), PTexto("@UltimosDigitos", ultimosDigitos), mensaje
        });
        var texto = mensaje.Value as string ?? string.Empty;
        return new ResultadoOperacion(texto.StartsWith("Pago registrado", StringComparison.Ordinal), texto, idReserva);
    }
}
