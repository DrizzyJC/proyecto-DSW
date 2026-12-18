using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Infrastructure;

public abstract class BaseController : Controller
{
    protected int IdUsuario => User.ObtenerIdUsuario();

    protected int IdCliente => User.ObtenerIdCliente();

    protected int IdTecnico => User.ObtenerIdTecnico();

    protected bool EsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

    protected IActionResult JsonResultado(ResultadoOperacion r) => Json(new { ok = r.Ok, mensaje = r.Mensaje, id = r.Id });

    protected IActionResult JsonError(string mensaje) => Json(new { ok = false, mensaje });

    protected IActionResult JsonPagina<T>(Paginado<T> p) => Json(new { items = p.Items, total = p.Total, pagina = p.Pagina, tam = p.Tam });

    protected static int Pagina(int? pagina) => pagina is null or < 1 ? 1 : pagina.Value;

    protected static int Tam(int? tam) => tam is null or < 1 ? 10 : Math.Min(tam.Value, 100);

    protected static string? Texto(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
