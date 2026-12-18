namespace TecniHogar.Web.Models;

public class LineaServicio
{
    public int IdServicio { get; set; }
    public int IdEspecialidad { get; set; }
    public string Nombre { get; set; } = "";
    public string? Especialidad { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int DuracionMinutos { get; set; }
    public decimal Subtotal { get; set; }
    public bool Activo { get; set; } = true;
}

public class LineaMaterial
{
    public int IdMaterial { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? UnidadMedida { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public int Stock { get; set; }
    public bool Activo { get; set; } = true;
}

public class Cotizacion
{
    public bool Ok { get; set; } = true;
    public string Mensaje { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal CargoDesplazamiento { get; set; }
    public decimal Igv { get; set; }
    public decimal Total { get; set; }
    public decimal Anticipo { get; set; }
    public int DuracionMinutos { get; set; }
    public decimal IgvPorcentaje { get; set; }
    public decimal AnticipoPorcentaje { get; set; }
    public List<LineaServicio> Servicios { get; set; } = new();
    public List<LineaMaterial> Materiales { get; set; } = new();
}

public class ReservaFila
{
    public int IdReserva { get; set; }
    public string NumeroReserva { get; set; } = "";
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public int IdEstado { get; set; }
    public string Estado { get; set; } = "";
    public int IdTecnico { get; set; }
    public string? Tecnico { get; set; }
    public string? Cliente { get; set; }
    public string? TelefonoCliente { get; set; }
    public string? Direccion { get; set; }
    public string? Distrito { get; set; }
    public decimal TotalEstimado { get; set; }
    public decimal? CostoFinal { get; set; }
    public decimal MontoAnticipo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaLimite { get; set; }
    public bool Calificada { get; set; }
    public int? Puntuacion { get; set; }
    public decimal? TotalCobrado { get; set; }
    public decimal? MontoTotal { get; set; }
}

public class PagoFila
{
    public int IdPago { get; set; }
    public string TipoPago { get; set; } = "";
    public string Metodo { get; set; } = "";
    public decimal Monto { get; set; }
    public string Estado { get; set; } = "";
    public string NumeroOperacion { get; set; } = "";
    public string? UltimosDigitos { get; set; }
    public DateTime FechaPago { get; set; }
}

public class HistorialFila
{
    public DateTime Fecha { get; set; }
    public string? EstadoAnterior { get; set; }
    public string EstadoNuevo { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string? Comentario { get; set; }
}

public class ReservaDetalle
{
    public int IdReserva { get; set; }
    public string NumeroReserva { get; set; } = "";
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public int DuracionMinutos { get; set; }
    public string DireccionServicio { get; set; } = "";
    public string IdDistrito { get; set; } = "";
    public string Distrito { get; set; } = "";
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public decimal Subtotal { get; set; }
    public decimal CargoDesplazamiento { get; set; }
    public decimal Igv { get; set; }
    public decimal TotalEstimado { get; set; }
    public decimal MontoAnticipo { get; set; }
    public decimal? CostoFinal { get; set; }
    public string? DetalleCostoFinal { get; set; }
    public int IdEstado { get; set; }
    public string Estado { get; set; } = "";
    public string? Observaciones { get; set; }
    public string? MotivoCierre { get; set; }
    public DateTime FechaRegistro { get; set; }
    public DateTime? FechaLimite { get; set; }
    public DateTime? FechaRespuesta { get; set; }
    public DateTime? FechaInicioServicio { get; set; }
    public DateTime? FechaFinServicio { get; set; }
    public int IdCliente { get; set; }
    public int IdUsuarioCliente { get; set; }
    public string Cliente { get; set; } = "";
    public string? TelefonoCliente { get; set; }
    public string? CorreoCliente { get; set; }
    public int IdTecnico { get; set; }
    public int IdUsuarioTecnico { get; set; }
    public string Tecnico { get; set; } = "";
    public string? TelefonoTecnico { get; set; }
    public decimal AnticipoNeto { get; set; }
    public decimal? Saldo { get; set; }
    public bool Calificada { get; set; }
    public int? Puntuacion { get; set; }
    public string? ComentarioCalificacion { get; set; }
    public List<LineaServicio> Servicios { get; set; } = new();
    public List<LineaMaterial> Materiales { get; set; } = new();
    public List<PagoFila> Pagos { get; set; } = new();
    public List<HistorialFila> Historial { get; set; } = new();
}

public class ItemRepetir
{
    public int IdServicio { get; set; }
    public int IdMaterial { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public int Stock { get; set; }
    public bool Vigente { get; set; }
}

public class ReservaRepetir
{
    public int IdTecnico { get; set; }
    public bool TecnicoVisible { get; set; }
    public List<ItemRepetir> Servicios { get; set; } = new();
    public List<ItemRepetir> Materiales { get; set; } = new();
}

public class ItemDto
{
    public int Id { get; set; }
    public int Cantidad { get; set; }
}

public class ReservaDto
{
    public int IdCliente { get; set; }
    public int IdUsuario { get; set; }
    public int IdTecnico { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public string DireccionServicio { get; set; } = "";
    public string IdDistrito { get; set; } = "";
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public string? Observaciones { get; set; }
    public string Metodo { get; set; } = "";
    public string NumeroOperacion { get; set; } = "";
    public string? UltimosDigitos { get; set; }
    public List<ItemDto> Servicios { get; set; } = new();
    public List<ItemDto> Materiales { get; set; } = new();
}

public class CarritoVM
{
    public Carrito Carrito { get; set; } = new();
    public Cotizacion Cotizacion { get; set; } = new();
    public string? IdDistrito { get; set; }
    public List<DistritoFila> Distritos { get; set; } = new();
}

public class CheckoutVM
{
    public Carrito Carrito { get; set; } = new();
    public Cotizacion Cotizacion { get; set; } = new();
    public TecnicoPerfil Tecnico { get; set; } = new();
    public ClienteFila Cliente { get; set; } = new();
    public List<DistritoFila> Distritos { get; set; } = new();
    public string IdDistrito { get; set; } = "";
    public string FechaMinima { get; set; } = "";
    public string FechaMaxima { get; set; } = "";
}
