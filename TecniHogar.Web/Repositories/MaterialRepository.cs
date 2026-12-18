using System.Data;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public record ResultadoAjusteStock(bool Ok, string Mensaje, int StockActual, bool StockBajo);

public interface IMaterialRepository
{
    Task<Paginado<MaterialFila>> ListarAsync(string? buscar, int? idEspecialidad, bool? estado, bool soloStockBajo, int pagina, int tam);
    Task<MaterialFila?> ObtenerAsync(int idMaterial);
    Task<ResultadoOperacion> InsertarAsync(MaterialFila m);
    Task<ResultadoOperacion> ActualizarAsync(MaterialFila m);
    Task<ResultadoOperacion> CambiarEstadoAsync(int idMaterial, bool estado);
    Task<Paginado<MaterialFila>> CatalogoAsync(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string orden, int pagina, int tam);
    Task<ResultadoAjusteStock> AjustarStockAsync(int idMaterial, int cantidad, string? motivo, int idAdmin);
}

public class MaterialRepository : BaseRepository, IMaterialRepository
{
    public MaterialRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<Paginado<MaterialFila>> ListarAsync(string? buscar, int? idEspecialidad, bool? estado, bool soloStockBajo, int pagina, int tam) =>
        PaginarAsync<MaterialFila>("usp_Material_Listar", pagina, tam,
            PTexto("@Buscar", buscar), P("@IdEspecialidad", idEspecialidad), P("@Estado", estado), P("@SoloStockBajo", soloStockBajo),
            P("@Pagina", pagina), P("@Tam", tam));

    public Task<MaterialFila?> ObtenerAsync(int idMaterial) =>
        ConsultarUnoAsync<MaterialFila>("usp_Material_Obtener", P("@IdMaterial", idMaterial));

    public Task<ResultadoOperacion> InsertarAsync(MaterialFila m) =>
        EjecutarOkAsync("usp_Material_Insertar", "@IdMaterial",
            P("@Codigo", m.Codigo.Trim().ToUpperInvariant()), P("@IdEspecialidad", m.IdEspecialidad), P("@Nombre", m.Nombre.Trim()),
            PTexto("@Descripcion", m.Descripcion), P("@UnidadMedida", m.UnidadMedida.Trim()), PDecimal("@PrecioUnitario", m.PrecioUnitario),
            P("@Stock", m.Stock), P("@StockMinimo", m.StockMinimo));

    public Task<ResultadoOperacion> ActualizarAsync(MaterialFila m) =>
        EjecutarOkAsync("usp_Material_Actualizar", null,
            P("@IdMaterial", m.IdMaterial), P("@Codigo", m.Codigo.Trim().ToUpperInvariant()), P("@IdEspecialidad", m.IdEspecialidad),
            P("@Nombre", m.Nombre.Trim()), PTexto("@Descripcion", m.Descripcion), P("@UnidadMedida", m.UnidadMedida.Trim()),
            PDecimal("@PrecioUnitario", m.PrecioUnitario), P("@StockMinimo", m.StockMinimo));

    public Task<ResultadoOperacion> CambiarEstadoAsync(int idMaterial, bool estado) =>
        EjecutarOkAsync("usp_Material_CambiarEstado", null, P("@IdMaterial", idMaterial), P("@Estado", estado));

    public Task<Paginado<MaterialFila>> CatalogoAsync(string? buscar, int? idEspecialidad, decimal? precioMin, decimal? precioMax, string orden, int pagina, int tam) =>
        PaginarAsync<MaterialFila>("usp_Material_Catalogo", pagina, tam,
            PTexto("@Buscar", buscar), P("@IdEspecialidad", idEspecialidad), PDecimal("@PrecioMin", precioMin), PDecimal("@PrecioMax", precioMax),
            P("@Orden", orden), P("@Pagina", pagina), P("@Tam", tam));

    public async Task<ResultadoAjusteStock> AjustarStockAsync(int idMaterial, int cantidad, string? motivo, int idAdmin)
    {
        var stock = Salida("@StockActual", SqlDbType.Int);
        var bajo = Salida("@StockBajo", SqlDbType.Bit);
        var ok = Salida("@Ok", SqlDbType.Bit);
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        await EjecutarAsync("usp_Material_AjustarStock", new[]
        {
            P("@IdMaterial", idMaterial), P("@Cantidad", cantidad), PTexto("@Motivo", motivo), P("@IdAdmin", idAdmin),
            stock, bajo, ok, mensaje
        });
        return new ResultadoAjusteStock(ok.Value is bool b && b, mensaje.Value as string ?? string.Empty,
            stock.Value is int s ? s : 0, bajo.Value is bool l && l);
    }
}
