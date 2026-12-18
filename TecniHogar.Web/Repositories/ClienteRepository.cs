using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IClienteRepository
{
    Task<Paginado<ClienteFila>> ListarAsync(string? buscar, string? estado, int pagina, int tam);
    Task<ClienteFila?> ObtenerAsync(int idCliente);
    Task<ResultadoOperacion> InsertarAsync(ClienteFila c, byte[] hash, byte[] sal);
    Task<ResultadoOperacion> ActualizarAsync(ClienteFila c, bool datosPersonales);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idCliente, bool activo);
}

public class ClienteRepository : BaseRepository, IClienteRepository
{
    public ClienteRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Paginado<ClienteFila>> ListarAsync(string? buscar, string? estado, int pagina, int tam) =>
        PaginarAsync<ClienteFila>("usp_Cliente_Listar", pagina, tam,
            PTexto("@Buscar", buscar), PTexto("@Estado", estado), P("@Pagina", pagina), P("@Tam", tam));

    public Task<ClienteFila?> ObtenerAsync(int idCliente) =>
        ConsultarUnoAsync<ClienteFila>("usp_Cliente_Obtener", P("@IdCliente", idCliente));

    public Task<ResultadoOperacion> InsertarAsync(ClienteFila c, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Cliente_Insertar", "@IdCliente",
            P("@Correo", c.Correo.Trim().ToLowerInvariant()), P("@ClaveHash", hash), P("@ClaveSalt", sal),
            P("@Nombres", c.Nombres.Trim()), P("@Apellidos", c.Apellidos.Trim()), P("@TipoDocumento", c.TipoDocumento),
            P("@NumeroDocumento", c.NumeroDocumento.Trim()), P("@Telefono", c.Telefono), P("@Direccion", c.Direccion.Trim()),
            P("@IdDistrito", c.IdDistrito), PTexto("@Referencia", c.Referencia),
            PCoordenada("@Latitud", c.Latitud), PCoordenada("@Longitud", c.Longitud));

    public Task<ResultadoOperacion> ActualizarAsync(ClienteFila c, bool datosPersonales) =>
        EjecutarOkAsync("usp_Cliente_Actualizar", null,
            P("@IdCliente", c.IdCliente), P("@Telefono", c.Telefono), P("@Direccion", c.Direccion.Trim()),
            P("@IdDistrito", c.IdDistrito), PTexto("@Referencia", c.Referencia),
            PCoordenada("@Latitud", c.Latitud), PCoordenada("@Longitud", c.Longitud),
            PTexto("@Correo", datosPersonales ? c.Correo.ToLowerInvariant() : null),
            PTexto("@Nombres", datosPersonales ? c.Nombres : null),
            PTexto("@Apellidos", datosPersonales ? c.Apellidos : null),
            PTexto("@TipoDocumento", datosPersonales ? c.TipoDocumento : null),
            PTexto("@NumeroDocumento", datosPersonales ? c.NumeroDocumento : null));

    public Task<ResultadoOperacion> CambiarEstadoAsync(int idCliente, bool activo) =>
        EjecutarOkAsync("usp_Cliente_CambiarEstado", null, P("@IdCliente", idCliente), P("@Activo", activo));
}
