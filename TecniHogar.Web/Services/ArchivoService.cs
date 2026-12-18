using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public record ArchivoGuardado(bool Ok, string Mensaje, string Ruta, string ContentType, int Tamano);

public interface IArchivoService
{
    Task<ArchivoGuardado> GuardarDocumentoAsync(IFormFile archivo);
    Task<ArchivoGuardado> GuardarFotoAsync(IFormFile archivo);
    Stream? AbrirDocumento(string ruta);
    void EliminarDocumento(string ruta);
}

public class ArchivoService : IArchivoService
{
    private static readonly string[] ExtensionesDocumento = { ".pdf", ".jpg", ".jpeg", ".png" };
    private static readonly string[] ExtensionesFoto = { ".jpg", ".jpeg", ".png" };
    private const int MaximoFotoMb = 2;

    private readonly IWebHostEnvironment _entorno;
    private readonly IConfiguration _configuracion;
    private readonly IParametroRepository _parametros;

    public ArchivoService(IWebHostEnvironment entorno, IConfiguration configuracion, IParametroRepository parametros)
    {
        _entorno = entorno;
        _configuracion = configuracion;
        _parametros = parametros;
    }

    private string RaizDocumentos
    {
        get
        {
            var ruta = _configuracion["Almacenamiento:RutaDocumentos"] ?? "App_Data/documentos";
            return Path.IsPathRooted(ruta) ? ruta : Path.Combine(_entorno.ContentRootPath, ruta);
        }
    }

    public async Task<ArchivoGuardado> GuardarDocumentoAsync(IFormFile archivo)
    {
        var maximoMb = int.TryParse(await _parametros.ObtenerAsync("MAX_ARCHIVO_MB"), out var mb) && mb > 0 ? mb : 5;
        var validacion = await ValidarAsync(archivo, ExtensionesDocumento, maximoMb, permitePdf: true);
        if (!validacion.Ok) return validacion;
        var nombre = $"{Guid.NewGuid():N}{ExtensionPorTipo(validacion.ContentType)}";
        Directory.CreateDirectory(RaizDocumentos);
        await using (var destino = File.Create(Path.Combine(RaizDocumentos, nombre)))
        await using (var origen = archivo.OpenReadStream())
            await origen.CopyToAsync(destino);
        return validacion with { Ruta = nombre };
    }

    public async Task<ArchivoGuardado> GuardarFotoAsync(IFormFile archivo)
    {
        var validacion = await ValidarAsync(archivo, ExtensionesFoto, MaximoFotoMb, permitePdf: false);
        if (!validacion.Ok) return validacion;
        var nombre = $"{Guid.NewGuid():N}{ExtensionPorTipo(validacion.ContentType)}";
        var carpeta = Path.Combine(_entorno.WebRootPath ?? Path.Combine(_entorno.ContentRootPath, "wwwroot"), "uploads", "fotos");
        Directory.CreateDirectory(carpeta);
        await using (var destino = File.Create(Path.Combine(carpeta, nombre)))
        await using (var origen = archivo.OpenReadStream())
            await origen.CopyToAsync(destino);
        return validacion with { Ruta = "/uploads/fotos/" + nombre };
    }

    public Stream? AbrirDocumento(string ruta)
    {
        var completa = Path.Combine(RaizDocumentos, Path.GetFileName(ruta));
        return File.Exists(completa) ? File.OpenRead(completa) : null;
    }

    public void EliminarDocumento(string ruta)
    {
        var completa = Path.Combine(RaizDocumentos, Path.GetFileName(ruta));
        if (File.Exists(completa)) File.Delete(completa);
    }

    private static async Task<ArchivoGuardado> ValidarAsync(IFormFile archivo, string[] extensiones, int maximoMb, bool permitePdf)
    {
        if (archivo is null || archivo.Length == 0) return Error("Selecciona un archivo.");
        if (archivo.Length > maximoMb * 1024L * 1024L) return Error($"El archivo no puede superar los {maximoMb} MB.");
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!extensiones.Contains(extension))
            return Error(permitePdf ? "Solo se aceptan archivos PDF, JPG o PNG." : "Solo se aceptan imágenes JPG o PNG.");
        var cabecera = new byte[8];
        await using (var flujo = archivo.OpenReadStream())
        {
            var leidos = await flujo.ReadAsync(cabecera.AsMemory(0, cabecera.Length));
            if (leidos < 3) return Error("El archivo está dañado o vacío.");
        }
        var tipo = DetectarTipo(cabecera);
        if (tipo is null || (tipo == "application/pdf" && !permitePdf))
            return Error(permitePdf ? "El contenido del archivo no corresponde a un PDF, JPG o PNG válido." : "El contenido del archivo no corresponde a una imagen JPG o PNG válida.");
        return new ArchivoGuardado(true, "Archivo válido.", string.Empty, tipo, (int)archivo.Length);
    }

    private static ArchivoGuardado Error(string mensaje) => new(false, mensaje, string.Empty, string.Empty, 0);

    private static string? DetectarTipo(byte[] c)
    {
        if (c[0] == 0x25 && c[1] == 0x50 && c[2] == 0x44 && c[3] == 0x46 && c[4] == 0x2D) return "application/pdf";
        if (c[0] == 0xFF && c[1] == 0xD8 && c[2] == 0xFF) return "image/jpeg";
        if (c[0] == 0x89 && c[1] == 0x50 && c[2] == 0x4E && c[3] == 0x47 && c[4] == 0x0D && c[5] == 0x0A && c[6] == 0x1A && c[7] == 0x0A) return "image/png";
        return null;
    }

    private static string ExtensionPorTipo(string tipo) => tipo switch
    {
        "application/pdf" => ".pdf",
        "image/png" => ".png",
        _ => ".jpg"
    };
}
