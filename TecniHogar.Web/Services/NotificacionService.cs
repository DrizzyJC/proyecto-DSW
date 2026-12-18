using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface INotificacionService
{
    Task<int> ContarAsync(int idUsuario);
    Task<Paginado<NotificacionFila>> ListarAsync(int idUsuario, bool soloNoLeidas, int pagina, int tam);
    Task MarcarLeidaAsync(int idUsuario, int? idNotificacion);
}

public class NotificacionService : INotificacionService
{
    private readonly INotificacionRepository _repositorio;

    public NotificacionService(INotificacionRepository repositorio) => _repositorio = repositorio;

    public Task<int> ContarAsync(int idUsuario) => _repositorio.ContarAsync(idUsuario);

    public Task<Paginado<NotificacionFila>> ListarAsync(int idUsuario, bool soloNoLeidas, int pagina, int tam) =>
        _repositorio.ListarAsync(idUsuario, soloNoLeidas, pagina, tam);

    public Task MarcarLeidaAsync(int idUsuario, int? idNotificacion) => _repositorio.MarcarLeidaAsync(idUsuario, idNotificacion);
}
