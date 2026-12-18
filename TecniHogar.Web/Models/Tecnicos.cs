namespace TecniHogar.Web.Models;

public class BusquedaTecnicoFiltro
{
    public int? IdEspecialidad { get; set; }
    public string? IdDistrito { get; set; }
    public decimal PuntajeMin { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
    public string Orden { get; set; } = "PUNTAJE";
    public int Pagina { get; set; } = 1;
    public int Tam { get; set; } = 9;
}

public class TecnicoBusqueda
{
    public int IdTecnico { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public int AniosExperiencia { get; set; }
    public decimal PuntajePromedio { get; set; }
    public int TotalCalificaciones { get; set; }
    public string? FotoRuta { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public double? DistanciaKm { get; set; }
}

public class TecnicoPerfil
{
    public int IdTecnico { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public int AniosExperiencia { get; set; }
    public string? Descripcion { get; set; }
    public string? FotoRuta { get; set; }
    public decimal PuntajePromedio { get; set; }
    public int TotalCalificaciones { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public string? EstadoVerificacion { get; set; }
    public bool Visible { get; set; }
    public List<EspecialidadFila> Especialidades { get; set; } = new();
    public List<DistritoFila> Distritos { get; set; } = new();
}

public class HorarioLibre
{
    public TimeSpan Inicio { get; set; }
    public TimeSpan Fin { get; set; }
}

public class CalificacionFila
{
    public int IdCalificacion { get; set; }
    public int Puntuacion { get; set; }
    public string? Comentario { get; set; }
    public DateTime Fecha { get; set; }
    public string NumeroReserva { get; set; } = "";
    public string Cliente { get; set; } = "";
}

public class DisponibilidadFila
{
    public int IdDisponibilidad { get; set; }
    public int IdTecnico { get; set; }
    public int DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}

public class BloqueoFila
{
    public int IdBloqueo { get; set; }
    public int IdTecnico { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string? Motivo { get; set; }
}

public class EventoAgenda
{
    public string Tipo { get; set; } = "";
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Estado { get; set; } = "";
    public string? Cliente { get; set; }
    public string? TelefonoCliente { get; set; }
    public string? Direccion { get; set; }
    public string? Distrito { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public decimal? TotalEstimado { get; set; }
}

public class DocumentoFila
{
    public int IdDocumento { get; set; }
    public int IdTecnico { get; set; }
    public int IdUsuarioTecnico { get; set; }
    public string TipoDocumento { get; set; } = "";
    public string NombreOriginal { get; set; } = "";
    public string RutaArchivo { get; set; } = "";
    public string ContentType { get; set; } = "";
    public int TamanoBytes { get; set; }
    public string Estado { get; set; } = "";
    public string? Observacion { get; set; }
    public DateTime FechaSubida { get; set; }
    public DateTime? FechaRevision { get; set; }
    public bool EsVigente { get; set; }
}
