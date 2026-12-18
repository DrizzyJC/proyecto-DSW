namespace TecniHogar.Web.Models;

public class PuntoFecha
{
    public DateTime Fecha { get; set; }
    public int Total { get; set; }
}

public class PuntoEstado
{
    public string Estado { get; set; } = "";
    public int Total { get; set; }
}

public class PuntoServicio
{
    public string Servicio { get; set; } = "";
    public int Total { get; set; }
}

public class KpiAdministrador
{
    public int ReservasMes { get; set; }
    public decimal IngresosMes { get; set; }
    public int TecnicosVerificados { get; set; }
    public int TecnicosPendientes { get; set; }
    public int ReclamosAbiertos { get; set; }
}

public class PanelAdministrador
{
    public KpiAdministrador Kpis { get; set; } = new();
    public List<PuntoFecha> ReservasPorDia { get; set; } = new();
    public List<PuntoEstado> ReservasPorEstado { get; set; } = new();
    public List<PuntoServicio> ServiciosTop { get; set; } = new();
}

public class KpiTecnico
{
    public int SolicitudesPendientes { get; set; }
    public int ServiciosMes { get; set; }
    public decimal IngresosMes { get; set; }
    public decimal PuntajePromedio { get; set; }
    public int TotalCalificaciones { get; set; }
}

public class ProximoServicio
{
    public int IdReserva { get; set; }
    public string NumeroReserva { get; set; } = "";
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public string Estado { get; set; } = "";
    public string? Cliente { get; set; }
    public string? Tecnico { get; set; }
}

public class PanelTecnico
{
    public KpiTecnico Kpis { get; set; } = new();
    public List<ProximoServicio> Proximos { get; set; } = new();
}

public class KpiCliente
{
    public int ReservasActivas { get; set; }
    public int ServiciosCompletados { get; set; }
    public int SaldosPendientes { get; set; }
}

public class PanelCliente
{
    public KpiCliente Kpis { get; set; } = new();
    public ProximoServicio? Proxima { get; set; }
}

public class InicioVM
{
    public string Rol { get; set; } = "";
    public bool Pendiente { get; set; }
    public PanelCliente? Cliente { get; set; }
    public PanelTecnico? Tecnico { get; set; }
    public PanelAdministrador? Administrador { get; set; }
}
