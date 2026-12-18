namespace TecniHogar.Web.Models;

public class ReclamoFila
{
    public int IdReclamo { get; set; }
    public string Tipo { get; set; } = "";
    public string Estado { get; set; } = "";
    public int IdReserva { get; set; }
    public string NumeroReserva { get; set; } = "";
    public string? Cliente { get; set; }
    public string? CorreoCliente { get; set; }
    public string? TelefonoCliente { get; set; }
    public int? IdTecnico { get; set; }
    public string? Tecnico { get; set; }
    public string? Detalle { get; set; }
    public string? PedidoConsumidor { get; set; }
    public string? Respuesta { get; set; }
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaRespuesta { get; set; }
    public string? EstadoReserva { get; set; }
    public DateTime? FechaReserva { get; set; }
    public decimal? TotalEstimado { get; set; }
    public decimal? PuntajePromedio { get; set; }
    public int? TotalCalificaciones { get; set; }
    public int? ReclamosDelTecnico { get; set; }
}

public class NotificacionFila
{
    public int IdNotificacion { get; set; }
    public string Tipo { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public string? Url { get; set; }
    public DateTime Fecha { get; set; }
    public bool Leida { get; set; }
}
