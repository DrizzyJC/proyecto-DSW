namespace TecniHogar.Web.Models;

public class AgregarCarritoRequest
{
    public string Tipo { get; set; } = "S";
    public int Id { get; set; }
    public int Cantidad { get; set; } = 1;
}

public class CotizarRequest
{
    public string? IdDistrito { get; set; }
}

public class SeleccionarTecnicoRequest
{
    public int IdTecnico { get; set; }
    public string? Fecha { get; set; }
    public string? Hora { get; set; }
}

public class ConfirmarReservaRequest
{
    public int IdTecnico { get; set; }
    public string Fecha { get; set; } = "";
    public string Hora { get; set; } = "";
    public string IdDistrito { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public string? Observaciones { get; set; }
    public string Metodo { get; set; } = "";
    public string? UltimosDigitos { get; set; }
}

public class CancelarReservaRequest
{
    public int IdReserva { get; set; }
    public string? Motivo { get; set; }
}

public class ResponderSolicitudRequest
{
    public int IdReserva { get; set; }
    public bool Acepta { get; set; }
    public string? Motivo { get; set; }
}

public class FinalizarServicioRequest
{
    public int IdReserva { get; set; }
    public decimal CostoFinal { get; set; }
    public string? Detalle { get; set; }
}

public class CobroRequest
{
    public int IdReserva { get; set; }
    public string Metodo { get; set; } = "";
    public string? UltimosDigitos { get; set; }
    public string? NumeroOperacion { get; set; }
}

public class CalificarRequest
{
    public int IdReserva { get; set; }
    public int Puntuacion { get; set; }
    public string? Comentario { get; set; }
}

public class ReclamoRequest
{
    public int IdReserva { get; set; }
    public string Tipo { get; set; } = "RECLAMO";
    public string Detalle { get; set; } = "";
    public string PedidoConsumidor { get; set; } = "";
    public bool AceptaDatos { get; set; }
}

public class DisponibilidadRequest
{
    public int IdDisponibilidad { get; set; }
    public int DiaSemana { get; set; }
    public string HoraInicio { get; set; } = "";
    public string HoraFin { get; set; } = "";
}

public class BloqueoRequest
{
    public string Fecha { get; set; } = "";
    public string HoraInicio { get; set; } = "";
    public string HoraFin { get; set; } = "";
    public string? Motivo { get; set; }
}

public class SuspensionRequest
{
    public int IdUsuario { get; set; }
    public string? Motivo { get; set; }
}

public class AjusteStockRequest
{
    public int IdMaterial { get; set; }
    public int Cantidad { get; set; }
    public string? Motivo { get; set; }
}

public class RevisionRequest
{
    public int Id { get; set; }
    public bool Aprobado { get; set; }
    public string? Observacion { get; set; }
}

public class VerificacionRequest
{
    public int IdTecnico { get; set; }
    public string Resultado { get; set; } = "";
    public string? Observacion { get; set; }
}

public class AtencionReclamoRequest
{
    public int IdReclamo { get; set; }
    public string Estado { get; set; } = "";
    public string? Respuesta { get; set; }
}
