using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Tecnico)]
public class ReporteController : BaseController
{
    private const int MaximoExportacion = 50000;

    private readonly IReporteService _reportes;
    private readonly IEspecialidadRepository _especialidades;
    private readonly IUbicacionRepository _ubicacion;
    private readonly ITecnicoRepository _tecnicos;

    public ReporteController(IReporteService reportes, IEspecialidadRepository especialidades, IUbicacionRepository ubicacion, ITecnicoRepository tecnicos)
    {
        _reportes = reportes;
        _especialidades = especialidades;
        _ubicacion = ubicacion;
        _tecnicos = tecnicos;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Reportes = _reportes.Definiciones(User.IsInRole(Roles.Tecnico));
        ViewBag.Especialidades = await _especialidades.ComboAsync();
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, false);
        ViewBag.Tecnicos = User.IsInRole(Roles.Administrador) ? (await _tecnicos.ListarAsync(null, null, null, 0, 0)).Items : new List<Models.TecnicoFila>();
        return View();
    }

    public Task<IActionResult> Reservas(int? pagina, int? tam) => Ejecutar("reservas", pagina, tam);

    public Task<IActionResult> Ingresos(int? pagina, int? tam) => Ejecutar("ingresos", pagina, tam);

    public Task<IActionResult> ServiciosTop(int? pagina, int? tam) => Ejecutar("servicios-top", pagina, tam);

    public Task<IActionResult> Ranking(int? pagina, int? tam) => Ejecutar("ranking", pagina, tam);

    public Task<IActionResult> Reclamos(int? pagina, int? tam) => Ejecutar("reclamos", pagina, tam);

    public Task<IActionResult> StockBajo(int? pagina, int? tam) => Ejecutar("stock-bajo", pagina, tam);

    public async Task<IActionResult> ExportarExcel(string reporte)
    {
        var preparado = await PrepararExportacionAsync(reporte);
        if (preparado.Error is not null) return preparado.Error;
        var bytes = _reportes.ExportarExcel(preparado.Definicion!, preparado.Resultado!, preparado.Subtitulo);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", NombreArchivo(preparado.Definicion!, "xlsx"));
    }

    public async Task<IActionResult> ExportarPdf(string reporte)
    {
        var preparado = await PrepararExportacionAsync(reporte);
        if (preparado.Error is not null) return preparado.Error;
        var bytes = _reportes.ExportarPdf(preparado.Definicion!, preparado.Resultado!, preparado.Subtitulo);
        return File(bytes, "application/pdf", NombreArchivo(preparado.Definicion!, "pdf"));
    }

    private async Task<IActionResult> Ejecutar(string clave, int? pagina, int? tam)
    {
        var definicion = Obtener(clave);
        if (definicion is null) return Forbid();
        var error = ValidarFechas();
        if (error is not null) return JsonError(error);
        var tamano = tam is 10 or 25 or 50 ? tam.Value : 10;
        var resultado = await _reportes.EjecutarAsync(definicion, Filtros(), Pagina(pagina), tamano, ForzarTecnico());
        return Json(new
        {
            titulo = definicion.Titulo,
            columnas = definicion.Columnas.Select(c => new { campo = Minuscula(c.Campo), titulo = c.Titulo, tipo = c.Tipo }),
            items = resultado.Filas.Select(f => f.ToDictionary(p => Minuscula(p.Key), p => p.Value)),
            total = resultado.Total,
            montoTotal = resultado.MontoTotal,
            pagina = Pagina(pagina),
            tam = tamano
        });
    }

    private async Task<(Models.DefinicionReporte? Definicion, Models.ResultadoReporte? Resultado, string Subtitulo, IActionResult? Error)> PrepararExportacionAsync(string reporte)
    {
        var definicion = Obtener(reporte);
        if (definicion is null) return (null, null, string.Empty, Forbid());
        var error = ValidarFechas();
        if (error is not null) return (null, null, string.Empty, BadRequest(error));
        var resultado = await _reportes.EjecutarAsync(definicion, Filtros(), 0, 10, ForzarTecnico());
        if (resultado.Filas.Count > MaximoExportacion)
            return (null, null, string.Empty, BadRequest($"El reporte supera las {MaximoExportacion:N0} filas. Acota los filtros e inténtalo nuevamente."));
        var subtitulo = $"Generado el {DateTime.Now:dd/MM/yyyy HH:mm} por {User.ObtenerNombre()}";
        return (definicion, resultado, subtitulo, null);
    }

    private Models.DefinicionReporte? Obtener(string clave)
    {
        var definicion = _reportes.Buscar(clave);
        if (definicion is null) return null;
        return User.IsInRole(Roles.Tecnico) && !definicion.PermiteTecnico ? null : definicion;
    }

    private int? ForzarTecnico() => User.IsInRole(Roles.Tecnico) ? IdTecnico : null;

    private Dictionary<string, string?> Filtros() =>
        Request.Query.Where(p => p.Key is not ("reporte" or "pagina" or "tam")).ToDictionary(p => p.Key, p => (string?)p.Value.ToString());

    private string? ValidarFechas()
    {
        var desde = Request.Query["desde"].ToString();
        var hasta = Request.Query["hasta"].ToString();
        if (DateTime.TryParseExact(desde, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            && DateTime.TryParseExact(hasta, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var h) && d > h)
            return "La fecha inicial no puede ser posterior a la fecha final.";
        return null;
    }

    private static string NombreArchivo(Models.DefinicionReporte definicion, string extension) =>
        $"Reporte_{definicion.Clave}_{DateTime.Now:yyyyMMdd_HHmm}.{extension}";

    private static string Minuscula(string campo) => char.ToLowerInvariant(campo[0]) + campo[1..];
}
