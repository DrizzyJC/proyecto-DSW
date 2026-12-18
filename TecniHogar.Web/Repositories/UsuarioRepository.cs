using System.Data;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IUsuarioRepository
{
    Task<UsuarioAcceso?> AutenticarAsync(string correo);
    Task<EstadoCuenta?> ObtenerEstadoAsync(int idUsuario);
    Task RegistrarAccesoAsync(int idUsuario);
    Task<ResultadoOperacion> RegistrarClienteAsync(RegistroClienteVM m, byte[] hash, byte[] sal);
    Task<ResultadoOperacion> RegistrarTecnicoAsync(RegistroTecnicoVM m, byte[] hash, byte[] sal);
    Task<ResultadoOperacion> CambiarClaveAsync(int idUsuario, byte[] hash, byte[] sal);
    Task<Paginado<UsuarioFila>> ListarAsync(string? buscar, int? idRol, string? estado, int pagina, int tam);
    Task<UsuarioFila?> ObtenerAsync(int idUsuario);
    Task<ResultadoOperacion> InsertarAsync(UsuarioFila u, byte[] hash, byte[] sal);
    Task<ResultadoOperacion> ActualizarAsync(UsuarioFila u);
    Task<ResultadoOperacion> SuspenderAsync(int idUsuario, string? motivo, int idAdmin);
    Task<ResultadoOperacion> ReactivarAsync(int idUsuario, int idAdmin);
    Task<ResultadoOperacion> RestablecerClaveAsync(int idUsuario, byte[] hash, byte[] sal);
}

public class UsuarioRepository : BaseRepository, IUsuarioRepository
{
    public UsuarioRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<UsuarioAcceso?> AutenticarAsync(string correo) =>
        ConsultarUnoAsync<UsuarioAcceso>("usp_Usuario_Autenticar", P("@Correo", correo));

    public Task<EstadoCuenta?> ObtenerEstadoAsync(int idUsuario) =>
        ConsultarUnoAsync<EstadoCuenta>("usp_Usuario_ObtenerEstado", P("@IdUsuario", idUsuario));

    public Task RegistrarAccesoAsync(int idUsuario) =>
        EjecutarAsync("usp_Usuario_RegistrarAcceso", new[] { P("@IdUsuario", idUsuario) });

    public Task<ResultadoOperacion> RegistrarClienteAsync(RegistroClienteVM m, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Usuario_RegistrarCliente", "@IdUsuario",
            P("@Correo", m.Correo.Trim().ToLowerInvariant()), P("@ClaveHash", hash), P("@ClaveSalt", sal),
            P("@Nombres", m.Nombres.Trim()), P("@Apellidos", m.Apellidos.Trim()), P("@TipoDocumento", m.TipoDocumento),
            P("@NumeroDocumento", m.NumeroDocumento.Trim()), P("@Telefono", m.Telefono), P("@Direccion", m.Direccion.Trim()),
            P("@IdDistrito", m.IdDistrito), PTexto("@Referencia", m.Referencia),
            PCoordenada("@Latitud", m.Latitud), PCoordenada("@Longitud", m.Longitud));

    public Task<ResultadoOperacion> RegistrarTecnicoAsync(RegistroTecnicoVM m, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Usuario_RegistrarTecnico", "@IdUsuario",
            P("@Correo", m.Correo.Trim().ToLowerInvariant()), P("@ClaveHash", hash), P("@ClaveSalt", sal),
            P("@Nombres", m.Nombres.Trim()), P("@Apellidos", m.Apellidos.Trim()), P("@TipoDocumento", m.TipoDocumento),
            P("@NumeroDocumento", m.NumeroDocumento.Trim()), P("@Telefono", m.Telefono),
            P("@AniosExperiencia", (byte)m.AniosExperiencia), P("@Descripcion", m.Descripcion.Trim()),
            P("@Especialidades", string.Join(",", m.IdsEspecialidad)), P("@Distritos", string.Join(",", m.IdsDistrito)),
            PCoordenada("@Latitud", m.Latitud), PCoordenada("@Longitud", m.Longitud),
            Salida("@IdTecnico", SqlDbType.Int));

    public Task<ResultadoOperacion> CambiarClaveAsync(int idUsuario, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Usuario_CambiarClave", null,
            P("@IdUsuario", idUsuario), P("@ClaveHash", hash), P("@ClaveSalt", sal));

    public Task<Paginado<UsuarioFila>> ListarAsync(string? buscar, int? idRol, string? estado, int pagina, int tam) =>
        PaginarAsync<UsuarioFila>("usp_Usuario_Listar", pagina, tam,
            PTexto("@Buscar", buscar), P("@IdRol", idRol), PTexto("@Estado", estado), P("@Pagina", pagina), P("@Tam", tam));

    public Task<UsuarioFila?> ObtenerAsync(int idUsuario) =>
        ConsultarUnoAsync<UsuarioFila>("usp_Usuario_Obtener", P("@IdUsuario", idUsuario));

    public Task<ResultadoOperacion> InsertarAsync(UsuarioFila u, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Usuario_Insertar", "@IdUsuario",
            P("@Correo", u.Correo.Trim().ToLowerInvariant()), P("@ClaveHash", hash), P("@ClaveSalt", sal),
            P("@Nombres", u.Nombres.Trim()), P("@Apellidos", u.Apellidos.Trim()), P("@TipoDocumento", u.TipoDocumento),
            P("@NumeroDocumento", u.NumeroDocumento.Trim()), P("@Telefono", u.Telefono), P("@IdRol", (byte)1));

    public Task<ResultadoOperacion> ActualizarAsync(UsuarioFila u) =>
        EjecutarOkAsync("usp_Usuario_Actualizar", null,
            P("@IdUsuario", u.IdUsuario), P("@Correo", u.Correo.Trim().ToLowerInvariant()), P("@Nombres", u.Nombres.Trim()),
            P("@Apellidos", u.Apellidos.Trim()), P("@TipoDocumento", u.TipoDocumento), P("@NumeroDocumento", u.NumeroDocumento.Trim()),
            P("@Telefono", u.Telefono));

    public Task<ResultadoOperacion> SuspenderAsync(int idUsuario, string? motivo, int idAdmin) =>
        EjecutarOkAsync("usp_Usuario_Suspender", null,
            P("@IdUsuario", idUsuario), PTexto("@Motivo", motivo), P("@IdAdmin", idAdmin));

    public Task<ResultadoOperacion> ReactivarAsync(int idUsuario, int idAdmin) =>
        EjecutarOkAsync("usp_Usuario_Reactivar", null, P("@IdUsuario", idUsuario), P("@IdAdmin", idAdmin));

    public Task<ResultadoOperacion> RestablecerClaveAsync(int idUsuario, byte[] hash, byte[] sal) =>
        EjecutarOkAsync("usp_Usuario_RestablecerClave", null,
            P("@IdUsuario", idUsuario), P("@ClaveHash", hash), P("@ClaveSalt", sal));
}
