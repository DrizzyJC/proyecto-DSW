using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IAgendaRepository
{
    Task<List<DisponibilidadFila>> ListarDisponibilidadAsync(int idTecnico);
    Task<ResultadoOperacion> GuardarDisponibilidadAsync(int idTecnico, int idDisponibilidad, int diaSemana, TimeSpan inicio, TimeSpan fin);
    Task<ResultadoOperacion> EliminarDisponibilidadAsync(int idTecnico, int idDisponibilidad);
    Task<List<BloqueoFila>> ListarBloqueosAsync(int idTecnico);
    Task<ResultadoOperacion> GuardarBloqueoAsync(int idTecnico, DateTime fecha, TimeSpan inicio, TimeSpan fin, string? motivo);
    Task<ResultadoOperacion> EliminarBloqueoAsync(int idTecnico, int idBloqueo);
    Task<List<EventoAgenda>> ListarAgendaAsync(int idTecnico, DateTime desde, DateTime hasta);
}

public class AgendaRepository : BaseRepository, IAgendaRepository
{
    public AgendaRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<List<DisponibilidadFila>> ListarDisponibilidadAsync(int idTecnico) =>
        ConsultarAsync<DisponibilidadFila>("usp_Disponibilidad_Listar", P("@IdTecnico", idTecnico));

    public Task<ResultadoOperacion> GuardarDisponibilidadAsync(int idTecnico, int idDisponibilidad, int diaSemana, TimeSpan inicio, TimeSpan fin) =>
        EjecutarOkAsync("usp_Disponibilidad_Guardar", "@IdGuardado",
            P("@IdTecnico", idTecnico), P("@IdDisponibilidad", idDisponibilidad), P("@DiaSemana", (byte)diaSemana),
            P("@HoraInicio", inicio), P("@HoraFin", fin));

    public Task<ResultadoOperacion> EliminarDisponibilidadAsync(int idTecnico, int idDisponibilidad) =>
        EjecutarOkAsync("usp_Disponibilidad_Eliminar", null, P("@IdTecnico", idTecnico), P("@IdDisponibilidad", idDisponibilidad));

    public Task<List<BloqueoFila>> ListarBloqueosAsync(int idTecnico) =>
        ConsultarAsync<BloqueoFila>("usp_Bloqueo_Listar", P("@IdTecnico", idTecnico));

    public Task<ResultadoOperacion> GuardarBloqueoAsync(int idTecnico, DateTime fecha, TimeSpan inicio, TimeSpan fin, string? motivo) =>
        EjecutarOkAsync("usp_Bloqueo_Guardar", "@IdBloqueo",
            P("@IdTecnico", idTecnico), P("@Fecha", fecha.Date), P("@HoraInicio", inicio), P("@HoraFin", fin), PTexto("@Motivo", motivo));

    public Task<ResultadoOperacion> EliminarBloqueoAsync(int idTecnico, int idBloqueo) =>
        EjecutarOkAsync("usp_Bloqueo_Eliminar", null, P("@IdTecnico", idTecnico), P("@IdBloqueo", idBloqueo));

    public Task<List<EventoAgenda>> ListarAgendaAsync(int idTecnico, DateTime desde, DateTime hasta) =>
        ConsultarAsync<EventoAgenda>("usp_Agenda_Listar", P("@IdTecnico", idTecnico), P("@Desde", desde.Date), P("@Hasta", hasta.Date));
}
