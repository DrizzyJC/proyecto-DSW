namespace TecniHogar.Web.Models;

public record ColumnaReporte(string Campo, string Titulo, string Tipo = "texto");

public record FiltroReporte(string Nombre, string Parametro, string Tipo);

public class DefinicionReporte
{
    public string Clave { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Procedimiento { get; set; } = "";
    public bool PermiteTecnico { get; set; }
    public List<FiltroReporte> Filtros { get; set; } = new();
    public List<ColumnaReporte> Columnas { get; set; } = new();
}

public class ResultadoReporte
{
    public List<Dictionary<string, object?>> Filas { get; set; } = new();
    public int Total { get; set; }
    public decimal? MontoTotal { get; set; }
}
