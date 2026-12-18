using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface IReporteService
{
    IReadOnlyList<DefinicionReporte> Definiciones(bool soloTecnico);
    DefinicionReporte? Buscar(string clave);
    Task<ResultadoReporte> EjecutarAsync(DefinicionReporte definicion, IDictionary<string, string?> filtros, int pagina, int tam, int? idTecnicoForzado);
    string Valor(Dictionary<string, object?> fila, ColumnaReporte columna);
    byte[] ExportarExcel(DefinicionReporte definicion, ResultadoReporte resultado, string subtitulo);
    byte[] ExportarPdf(DefinicionReporte definicion, ResultadoReporte resultado, string subtitulo);
}

public class ReporteService : IReporteService
{
    private static readonly FiltroReporte Desde = new("desde", "@Desde", "fecha");
    private static readonly FiltroReporte Hasta = new("hasta", "@Hasta", "fecha");
    private static readonly FiltroReporte Especialidad = new("idEspecialidad", "@IdEspecialidad", "entero");
    private static readonly FiltroReporte Tecnico = new("idTecnico", "@IdTecnico", "entero");

    private static readonly List<DefinicionReporte> Catalogo = new()
    {
        new DefinicionReporte
        {
            Clave = "reservas", Titulo = "Reservas por periodo", Procedimiento = "usp_Reporte_Reservas", PermiteTecnico = true,
            Filtros = { Desde, Hasta, new("idEstado", "@IdEstado", "byte"), Especialidad, new("idDistrito", "@IdDistrito", "texto"), Tecnico },
            Columnas =
            {
                new("NumeroReserva", "N.° de reserva"), new("Fecha", "Fecha", "fecha"), new("HoraInicio", "Hora", "hora"),
                new("Estado", "Estado"), new("Cliente", "Cliente"), new("Tecnico", "Técnico"), new("Distrito", "Distrito"),
                new("TotalEstimado", "Total estimado", "moneda"), new("CostoFinal", "Costo final", "moneda")
            }
        },
        new DefinicionReporte
        {
            Clave = "ingresos", Titulo = "Ingresos por técnico y especialidad", Procedimiento = "usp_Reporte_Ingresos", PermiteTecnico = true,
            Filtros = { Desde, Hasta, Tecnico, Especialidad },
            Columnas =
            {
                new("Tecnico", "Técnico"), new("Especialidad", "Especialidad"), new("Reservas", "Reservas", "entero"),
                new("Servicios", "Servicios", "entero"), new("Ingresos", "Ingresos", "moneda")
            }
        },
        new DefinicionReporte
        {
            Clave = "servicios-top", Titulo = "Servicios más contratados", Procedimiento = "usp_Reporte_ServiciosTop",
            Filtros = { Desde, Hasta, Especialidad },
            Columnas =
            {
                new("Servicio", "Servicio"), new("Especialidad", "Especialidad"), new("Reservas", "Reservas", "entero"),
                new("Cantidad", "Unidades", "entero"), new("Monto", "Monto", "moneda")
            }
        },
        new DefinicionReporte
        {
            Clave = "ranking", Titulo = "Ranking de técnicos", Procedimiento = "usp_Reporte_Ranking",
            Filtros = { Especialidad },
            Columnas =
            {
                new("Tecnico", "Técnico"), new("EstadoVerificacion", "Verificación"), new("AniosExperiencia", "Años de experiencia", "entero"),
                new("PuntajePromedio", "Puntaje", "decimal"), new("TotalCalificaciones", "Calificaciones", "entero"),
                new("ServiciosCompletados", "Servicios completados", "entero")
            }
        },
        new DefinicionReporte
        {
            Clave = "reclamos", Titulo = "Reclamos y quejas", Procedimiento = "usp_Reporte_Reclamos",
            Filtros = { Desde, Hasta, new("estado", "@Estado", "texto"), new("tipo", "@Tipo", "texto") },
            Columnas =
            {
                new("IdReclamo", "N.°", "entero"), new("Tipo", "Tipo"), new("Estado", "Estado"), new("NumeroReserva", "Reserva"),
                new("Cliente", "Cliente"), new("Tecnico", "Técnico"), new("FechaRegistro", "Registrado", "fechahora"),
                new("FechaRespuesta", "Respondido", "fechahora")
            }
        },
        new DefinicionReporte
        {
            Clave = "stock-bajo", Titulo = "Materiales con stock bajo", Procedimiento = "usp_Reporte_StockBajo",
            Filtros = { Especialidad },
            Columnas =
            {
                new("Codigo", "Código"), new("Material", "Material"), new("Especialidad", "Especialidad"), new("UnidadMedida", "Unidad"),
                new("Stock", "Stock", "entero"), new("StockMinimo", "Stock mínimo", "entero"), new("Faltante", "Faltante", "entero")
            }
        }
    };

    private readonly IReporteRepository _repositorio;

    public ReporteService(IReporteRepository repositorio) => _repositorio = repositorio;

    public IReadOnlyList<DefinicionReporte> Definiciones(bool soloTecnico) =>
        Catalogo.Where(d => !soloTecnico || d.PermiteTecnico).ToList();

    public DefinicionReporte? Buscar(string clave) => Catalogo.FirstOrDefault(d => d.Clave == clave);

    public Task<ResultadoReporte> EjecutarAsync(DefinicionReporte definicion, IDictionary<string, string?> filtros, int pagina, int tam, int? idTecnicoForzado)
    {
        var parametros = new List<SqlParameter>();
        foreach (var filtro in definicion.Filtros)
        {
            if (filtro.Nombre == "idTecnico" && idTecnicoForzado is int forzado)
            {
                parametros.Add(new SqlParameter(filtro.Parametro, SqlDbType.Int) { Value = forzado });
                continue;
            }
            filtros.TryGetValue(filtro.Nombre, out var valor);
            var parametro = Construir(filtro, valor);
            if (parametro is not null) parametros.Add(parametro);
        }
        parametros.Add(new SqlParameter("@Pagina", SqlDbType.Int) { Value = pagina });
        parametros.Add(new SqlParameter("@Tam", SqlDbType.Int) { Value = tam });
        return _repositorio.EjecutarReporteAsync(definicion.Procedimiento, parametros.ToArray());
    }

    public string Valor(Dictionary<string, object?> fila, ColumnaReporte columna)
    {
        if (!fila.TryGetValue(columna.Campo, out var valor) || valor is null) return string.Empty;
        return columna.Tipo switch
        {
            "moneda" => Convert.ToDecimal(valor, CultureInfo.InvariantCulture).ToString("N2", CultureInfo.InvariantCulture),
            "decimal" => Convert.ToDecimal(valor, CultureInfo.InvariantCulture).ToString("0.00", CultureInfo.InvariantCulture),
            "fecha" => ((DateTime)valor).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            "fechahora" => ((DateTime)valor).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
            "hora" => valor is TimeSpan hora ? $"{hora.Hours:00}:{hora.Minutes:00}" : valor.ToString() ?? string.Empty,
            _ => Convert.ToString(valor, CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    public byte[] ExportarExcel(DefinicionReporte definicion, ResultadoReporte resultado, string subtitulo)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Reporte");
        hoja.Cell(1, 1).Value = definicion.Titulo;
        hoja.Cell(1, 1).Style.Font.Bold = true;
        hoja.Cell(1, 1).Style.Font.FontSize = 14;
        hoja.Cell(2, 1).Value = subtitulo;
        for (var c = 0; c < definicion.Columnas.Count; c++)
        {
            var celda = hoja.Cell(4, c + 1);
            celda.Value = definicion.Columnas[c].Titulo;
            celda.Style.Font.Bold = true;
            celda.Style.Font.FontColor = XLColor.White;
            celda.Style.Fill.BackgroundColor = XLColor.FromHtml("#0B5ED7");
        }
        var fila = 5;
        foreach (var datos in resultado.Filas)
        {
            for (var c = 0; c < definicion.Columnas.Count; c++)
            {
                var columna = definicion.Columnas[c];
                var celda = hoja.Cell(fila, c + 1);
                datos.TryGetValue(columna.Campo, out var valor);
                if (valor is null) continue;
                switch (columna.Tipo)
                {
                    case "moneda":
                        celda.Value = Convert.ToDouble(valor, CultureInfo.InvariantCulture);
                        celda.Style.NumberFormat.Format = "\"S/\" #,##0.00";
                        break;
                    case "decimal":
                        celda.Value = Convert.ToDouble(valor, CultureInfo.InvariantCulture);
                        celda.Style.NumberFormat.Format = "0.00";
                        break;
                    case "entero":
                        celda.Value = Convert.ToDouble(valor, CultureInfo.InvariantCulture);
                        break;
                    case "fecha":
                        celda.Value = (DateTime)valor;
                        celda.Style.DateFormat.Format = "dd/MM/yyyy";
                        break;
                    case "fechahora":
                        celda.Value = (DateTime)valor;
                        celda.Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                        break;
                    default:
                        celda.Value = Valor(datos, columna);
                        break;
                }
            }
            fila++;
        }
        hoja.Cell(fila + 1, 1).Value = $"Total de registros: {resultado.Total}";
        if (resultado.MontoTotal.HasValue)
            hoja.Cell(fila + 2, 1).Value = "Monto total: S/ " + resultado.MontoTotal.Value.ToString("N2", CultureInfo.InvariantCulture);
        hoja.Columns().AdjustToContents();
        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }

    public byte[] ExportarPdf(DefinicionReporte definicion, ResultadoReporte resultado, string subtitulo)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var total = $"Total de registros: {resultado.Total}"
                    + (resultado.MontoTotal.HasValue ? "   ·   Monto total: S/ " + resultado.MontoTotal.Value.ToString("N2", CultureInfo.InvariantCulture) : string.Empty);
        var documento = Document.Create(contenedor =>
        {
            contenedor.Page(pagina =>
            {
                pagina.Size(PageSizes.A4.Landscape());
                pagina.Margin(25);
                pagina.DefaultTextStyle(estilo => estilo.FontSize(9));
                pagina.Header().Column(columna =>
                {
                    columna.Item().Text(definicion.Titulo).Bold().FontSize(15);
                    columna.Item().Text(subtitulo).FontSize(8).FontColor(Colors.Grey.Darken1);
                });
                pagina.Content().PaddingVertical(10).Column(columna =>
                {
                    columna.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(columnas =>
                        {
                            foreach (var _ in definicion.Columnas) columnas.RelativeColumn();
                        });
                        tabla.Header(cabecera =>
                        {
                            foreach (var columna in definicion.Columnas)
                                cabecera.Cell().Background(Colors.Blue.Darken2).Padding(4).Text(columna.Titulo).FontColor(Colors.White).Bold();
                        });
                        foreach (var datos in resultado.Filas)
                            foreach (var columna in definicion.Columnas)
                                tabla.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Valor(datos, columna));
                    });
                    columna.Item().PaddingTop(8).Text(total).Bold();
                });
                pagina.Footer().AlignCenter().Text(texto =>
                {
                    texto.Span("Página ");
                    texto.CurrentPageNumber();
                    texto.Span(" de ");
                    texto.TotalPages();
                });
            });
        });
        return documento.GeneratePdf();
    }

    private static SqlParameter? Construir(FiltroReporte filtro, string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        valor = valor.Trim();
        switch (filtro.Tipo)
        {
            case "fecha":
                return DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)
                    ? new SqlParameter(filtro.Parametro, SqlDbType.Date) { Value = fecha }
                    : null;
            case "entero":
                return int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out var entero)
                    ? new SqlParameter(filtro.Parametro, SqlDbType.Int) { Value = entero }
                    : null;
            case "byte":
                return byte.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out var corto)
                    ? new SqlParameter(filtro.Parametro, SqlDbType.TinyInt) { Value = corto }
                    : null;
            default:
                return new SqlParameter(filtro.Parametro, SqlDbType.VarChar, 12) { Value = valor.Length > 12 ? valor[..12] : valor };
        }
    }
}
