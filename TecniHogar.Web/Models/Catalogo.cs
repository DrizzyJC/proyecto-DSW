namespace TecniHogar.Web.Models;

public class UsuarioFila
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string? Rol { get; set; }
    public string Correo { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public string TipoDocumento { get; set; } = "DNI";
    public string NumeroDocumento { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string? Estado { get; set; }
    public string? MotivoSuspension { get; set; }
    public DateTime? FechaRegistro { get; set; }
    public DateTime? UltimoAcceso { get; set; }
}

public class ClienteFila
{
    public int IdCliente { get; set; }
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public string TipoDocumento { get; set; } = "DNI";
    public string NumeroDocumento { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string IdDistrito { get; set; } = "";
    public string? Distrito { get; set; }
    public bool DistritoConCobertura { get; set; }
    public string? IdProvincia { get; set; }
    public string? IdDepartamento { get; set; }
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public string? Estado { get; set; }
}

public class TecnicoFila
{
    public int IdTecnico { get; set; }
    public int IdUsuario { get; set; }
    public string Correo { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string? NombreCompleto { get; set; }
    public string TipoDocumento { get; set; } = "DNI";
    public string NumeroDocumento { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string? Estado { get; set; }
    public int AniosExperiencia { get; set; }
    public string? Descripcion { get; set; }
    public string? FotoRuta { get; set; }
    public string? EstadoVerificacion { get; set; }
    public DateTime? FechaVerificacion { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public decimal PuntajePromedio { get; set; }
    public int TotalCalificaciones { get; set; }
    public string? Especialidades { get; set; }
    public string? Distritos { get; set; }
    public string? IdsEspecialidad { get; set; }
    public string? IdsDistrito { get; set; }
    public bool TieneDisponibilidad { get; set; }
}

public class EspecialidadFila
{
    public int IdEspecialidad { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string? Icono { get; set; }
    public bool Estado { get; set; } = true;
    public int ServiciosActivos { get; set; }
}

public class ServicioFila
{
    public int IdServicio { get; set; }
    public int IdEspecialidad { get; set; }
    public string? Especialidad { get; set; }
    public string? Icono { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public decimal PrecioBase { get; set; }
    public int DuracionMinutos { get; set; }
    public bool Estado { get; set; } = true;
    public bool EspecialidadActiva { get; set; }
}

public class MaterialFila
{
    public int IdMaterial { get; set; }
    public string Codigo { get; set; } = "";
    public int IdEspecialidad { get; set; }
    public string? Especialidad { get; set; }
    public string? Icono { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string UnidadMedida { get; set; } = "";
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public bool Estado { get; set; } = true;
    public bool StockBajo { get; set; }
    public bool Agotado { get; set; }
    public bool EspecialidadActiva { get; set; }
}

public class DepartamentoFila
{
    public string IdDepartamento { get; set; } = "";
    public string Nombre { get; set; } = "";
}

public class ProvinciaFila
{
    public string IdProvincia { get; set; } = "";
    public string IdDepartamento { get; set; } = "";
    public string Nombre { get; set; } = "";
}

public class DistritoFila
{
    public string IdDistrito { get; set; } = "";
    public string IdProvincia { get; set; } = "";
    public string? Provincia { get; set; }
    public string? IdDepartamento { get; set; }
    public string? Departamento { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
    public decimal CargoDesplazamiento { get; set; }
    public bool EsCobertura { get; set; }
    public bool Estado { get; set; } = true;
}

public class ParametroFila
{
    public string Clave { get; set; } = "";
    public string Valor { get; set; } = "";
    public string? Descripcion { get; set; }
}
