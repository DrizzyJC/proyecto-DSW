using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface INotificacionRepository
{
    Task<int> ContarAsync(int idUsuario);
    Task<Paginado<NotificacionFila>> ListarAsync(int idUsuario, bool soloNoLeidas, int pagina, int tam);
    Task MarcarLeidaAsync(int idUsuario, int? idNotificacion);
}

public class NotificacionRepository : BaseRepository, INotificacionRepository
{
    public NotificacionRepository(IConfiguration configuracion) : base(configuracion) { }

    public async Task<int> ContarAsync(int idUsuario) =>
        Convert.ToInt32(await EscalarAsync("usp_Notificacion_Contar", P("@IdUsuario", idUsuario)) ?? 0);

    public Task<Paginado<NotificacionFila>> ListarAsync(int idUsuario, bool soloNoLeidas, int pagina, int tam) =>
        PaginarAsync<NotificacionFila>("usp_Notificacion_Listar", pagina, tam,
            P("@IdUsuario", idUsuario), P("@SoloNoLeidas", soloNoLeidas), P("@Pagina", pagina), P("@Tam", tam));

    public Task MarcarLeidaAsync(int idUsuario, int? idNotificacion) =>
        EscalarAsync("usp_Notificacion_MarcarLeida", P("@IdUsuario", idUsuario), P("@IdNotificacion", idNotificacion));
}
