using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface ICotizacionService
{
    Task<Cotizacion> CalcularAsync(Carrito carrito, string? idDistrito);
}

public class CotizacionService : ICotizacionService
{
    private readonly ICotizacionRepository _repositorio;

    public CotizacionService(ICotizacionRepository repositorio) => _repositorio = repositorio;

    public Task<Cotizacion> CalcularAsync(Carrito carrito, string? idDistrito) =>
        _repositorio.CalcularAsync(string.IsNullOrWhiteSpace(idDistrito) ? null : idDistrito,
            Agrupar(carrito, "S"), Agrupar(carrito, "M"));

    internal static List<ItemDto> Agrupar(Carrito carrito, string tipo) =>
        carrito.Items.Where(i => i.Tipo == tipo && i.Cantidad > 0)
            .GroupBy(i => i.Id)
            .Select(g => new ItemDto { Id = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
            .ToList();
}
