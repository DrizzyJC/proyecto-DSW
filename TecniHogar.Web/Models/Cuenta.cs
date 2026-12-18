using System.ComponentModel.DataAnnotations;
using TecniHogar.Web.Infrastructure;

namespace TecniHogar.Web.Models;

public class UsuarioAcceso
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string Rol { get; set; } = "";
    public string Correo { get; set; } = "";
    public byte[] ClaveHash { get; set; } = Array.Empty<byte>();
    public byte[] ClaveSalt { get; set; } = Array.Empty<byte>();
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Estado { get; set; } = "";
    public string? MotivoSuspension { get; set; }
    public int? IdCliente { get; set; }
    public int? IdTecnico { get; set; }
    public string? EstadoVerificacion { get; set; }
}

public class EstadoCuenta
{
    public int IdUsuario { get; set; }
    public string Estado { get; set; } = "";
    public string? MotivoSuspension { get; set; }
    public string? EstadoVerificacion { get; set; }
}

public record ResultadoLogin(bool Ok, string Mensaje, UsuarioAcceso? Usuario);

public class LoginVM
{
    [Required(ErrorMessage = "Ingresa tu correo."), EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public abstract class RegistroBaseVM
{
    [Required(ErrorMessage = "Ingresa tus nombres."), StringLength(80)]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tus apellidos."), StringLength(80)]
    public string Apellidos { get; set; } = "";

    [Required(ErrorMessage = "Selecciona el tipo de documento.")]
    [Display(Name = "Tipo de documento")]
    public string TipoDocumento { get; set; } = "DNI";

    [Required(ErrorMessage = "Ingresa tu número de documento."), StringLength(15, MinimumLength = 6, ErrorMessage = "El documento debe tener entre 6 y 15 caracteres.")]
    [Display(Name = "Número de documento")]
    public string NumeroDocumento { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu celular."), RegularExpression(@"^9\d{8}$", ErrorMessage = "Ingresa un celular de 9 dígitos que empiece con 9.")]
    [Display(Name = "Celular")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu correo."), EmailAddress(ErrorMessage = "Ingresa un correo válido."), StringLength(120)]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingresa una contraseña."), RegularExpression(PasswordHasher.ExpresionPolitica, ErrorMessage = PasswordHasher.MensajePolitica)]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = "";

    [Required(ErrorMessage = "Confirma tu contraseña."), Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarClave { get; set; } = "";
    public bool AceptaPolitica { get; set; } = false;

    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
}

public class RegistroClienteVM : RegistroBaseVM
{
    [Required(ErrorMessage = "Ingresa la dirección del servicio."), StringLength(200)]
    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "Selecciona tu distrito.")]
    [Display(Name = "Distrito")]
    public string IdDistrito { get; set; } = "";

    [StringLength(150)]
    public string? Referencia { get; set; }

    public string? IdDepartamento { get; set; }
    public string? IdProvincia { get; set; }
}

public class RegistroTecnicoVM : RegistroBaseVM
{
    [Range(0, 60, ErrorMessage = "Ingresa los años de experiencia (0 a 60).")]
    [Display(Name = "Años de experiencia")]
    public int AniosExperiencia { get; set; }

    [Required(ErrorMessage = "Cuéntanos sobre tu experiencia."), StringLength(500, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 500 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "Selecciona al menos una especialidad.")]
    public List<int> IdsEspecialidad { get; set; } = new();

    [Required(ErrorMessage = "Selecciona al menos un distrito de atención.")]
    public List<string> IdsDistrito { get; set; } = new();
}

public class CambiarClaveVM
{
    [Required(ErrorMessage = "Ingresa tu contraseña actual.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña actual")]
    public string ClaveActual { get; set; } = "";

    [Required(ErrorMessage = "Ingresa la nueva contraseña."), RegularExpression(PasswordHasher.ExpresionPolitica, ErrorMessage = PasswordHasher.MensajePolitica)]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string ClaveNueva { get; set; } = "";

    [Required(ErrorMessage = "Confirma la nueva contraseña."), Compare(nameof(ClaveNueva), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar nueva contraseña")]
    public string ConfirmarClave { get; set; } = "";
}

public class PerfilVM
{
    public string Rol { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string TipoDocumento { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";

    [Required(ErrorMessage = "Ingresa tu celular."), RegularExpression(@"^9\d{8}$", ErrorMessage = "Ingresa un celular de 9 dígitos que empiece con 9.")]
    public string Telefono { get; set; } = "";

    public string? Direccion { get; set; }
    public string? IdDistrito { get; set; }
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }

    public int AniosExperiencia { get; set; }
    public string? Descripcion { get; set; }
    public string? FotoRuta { get; set; }
    public string? EstadoVerificacion { get; set; }
    public bool TieneDisponibilidad { get; set; }
    public List<int> IdsEspecialidad { get; set; } = new();
    public List<string> IdsDistrito { get; set; } = new();
}
