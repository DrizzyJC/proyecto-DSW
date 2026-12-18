using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface ICotizacionRepository
{
    Task<Cotizacion> CalcularAsync(string? idDistrito, IEnumerable<ItemDto> servicios, IEnumerable<ItemDto> materiales);
}

public class CotizacionRepository : BaseRepository, ICotizacionRepository
{
    public CotizacionRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Cotizacion> CalcularAsync(string? idDistrito, IEnumerable<ItemDto> servicios, IEnumerable<ItemDto> materiales) =>
        LeerVariosAsync<Cotizacion>("usp_Cotizacion_Calcular", async lector =>
        {
            var cotizacion = (await LeerListaAsync<Cotizacion>(lector)).FirstOrDefault() ?? new Cotizacion();
            await lector.NextResultAsync();
            cotizacion.Servicios = await LeerListaAsync<LineaServicio>(lector);
            await lector.NextResultAsync();
            cotizacion.Materiales = await LeerListaAsync<LineaMaterial>(lector);
            return cotizacion;
        },
        PTexto("@IdDistrito", idDistrito),
        PTabla("@Servicios", "dbo.TipoItemServicio", TablaItems("IdServicio", servicios, typeof(short))),
        PTabla("@Materiales", "dbo.TipoItemMaterial", TablaItems("IdMaterial", materiales, typeof(int))));
}
