using System.Data;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IDocumentoRepository
{
    Task<ResultadoOperacion> InsertarAsync(int idTecnico, string tipo, string nombreOriginal, string ruta, string contentType, int tamano);
    Task<List<DocumentoFila>> ListarPorTecnicoAsync(int idTecnico);
    Task<DocumentoFila?> ObtenerAsync(int idDocumento);
    Task<ResultadoOperacion> RevisarAsync(int idDocumento, bool aprobado, string? observacion, int idAdmin);
}

public class DocumentoRepository : BaseRepository, IDocumentoRepository
{
    public DocumentoRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<ResultadoOperacion> InsertarAsync(int idTecnico, string tipo, string nombreOriginal, string ruta, string contentType, int tamano) =>
        EjecutarOkAsync("usp_Documento_Insertar", "@IdDocumento",
            P("@IdTecnico", idTecnico), P("@TipoDocumento", tipo), P("@NombreOriginal", nombreOriginal), P("@RutaArchivo", ruta),
            P("@ContentType", contentType), P("@TamanoBytes", tamano), Salida("@EnRevision", SqlDbType.Bit));

    public Task<List<DocumentoFila>> ListarPorTecnicoAsync(int idTecnico) =>
        ConsultarAsync<DocumentoFila>("usp_Documento_ListarPorTecnico", P("@IdTecnico", idTecnico));

    public Task<DocumentoFila?> ObtenerAsync(int idDocumento) =>
        ConsultarUnoAsync<DocumentoFila>("usp_Documento_Obtener", P("@IdDocumento", idDocumento));

    public Task<ResultadoOperacion> RevisarAsync(int idDocumento, bool aprobado, string? observacion, int idAdmin) =>
        EjecutarOkAsync("usp_Documento_Revisar", null,
            P("@IdDocumento", idDocumento), P("@Aprobado", aprobado), PTexto("@Observacion", observacion), P("@IdAdmin", idAdmin));
}
