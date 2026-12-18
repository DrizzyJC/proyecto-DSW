using System.Data;
using Microsoft.Data.SqlClient;
using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public abstract class BaseRepository
{
    private readonly string _cadena;

    protected BaseRepository(IConfiguration configuracion)
    {
        _cadena = configuracion.GetConnectionString("TecniHogarDB")
                  ?? throw new InvalidOperationException("Falta la cadena de conexión TecniHogarDB en appsettings.json.");
    }

    protected static SqlParameter P(string nombre, object? valor) => new(nombre, valor ?? DBNull.Value);

    protected static SqlParameter PTexto(string nombre, string? valor) =>
        new(nombre, string.IsNullOrWhiteSpace(valor) ? (object)DBNull.Value : valor.Trim());

    protected static SqlParameter PDecimal(string nombre, decimal? valor, byte precision = 10, byte escala = 2) =>
        new(nombre, SqlDbType.Decimal) { Precision = precision, Scale = escala, Value = valor.HasValue ? valor.Value : DBNull.Value };

    protected static SqlParameter PCoordenada(string nombre, decimal? valor) => PDecimal(nombre, valor, 9, 6);

    protected static SqlParameter PTabla(string nombre, string tipo, DataTable tabla) =>
        new(nombre, SqlDbType.Structured) { TypeName = tipo, Value = tabla };

    protected static SqlParameter Salida(string nombre, SqlDbType tipo, int tamano = 0) =>
        tamano > 0
            ? new SqlParameter(nombre, tipo, tamano) { Direction = ParameterDirection.Output }
            : new SqlParameter(nombre, tipo) { Direction = ParameterDirection.Output };

    private static SqlCommand Comando(SqlConnection conexion, string procedimiento, IEnumerable<SqlParameter> parametros)
    {
        var nombre = procedimiento.StartsWith("dbo.", StringComparison.Ordinal) ? procedimiento : "dbo." + procedimiento;
        var comando = new SqlCommand(nombre, conexion) { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
        foreach (var parametro in parametros) comando.Parameters.Add(parametro);
        return comando;
    }

    protected static async Task<List<T>> LeerListaAsync<T>(SqlDataReader lector) where T : new()
    {
        var lista = new List<T>();
        while (await lector.ReadAsync()) lista.Add(Mapeo.Leer<T>(lector));
        return lista;
    }

    protected async Task<List<T>> ConsultarAsync<T>(string procedimiento, params SqlParameter[] parametros) where T : new()
    {
        await using var conexion = new SqlConnection(_cadena);
        await using var comando = Comando(conexion, procedimiento, parametros);
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        return await LeerListaAsync<T>(lector);
    }

    protected async Task<T?> ConsultarUnoAsync<T>(string procedimiento, params SqlParameter[] parametros) where T : class, new()
    {
        var lista = await ConsultarAsync<T>(procedimiento, parametros);
        return lista.FirstOrDefault();
    }

    protected async Task<Paginado<T>> PaginarAsync<T>(string procedimiento, int pagina, int tam, params SqlParameter[] parametros) where T : new()
    {
        await using var conexion = new SqlConnection(_cadena);
        await using var comando = Comando(conexion, procedimiento, parametros);
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        var resultado = new Paginado<T> { Pagina = pagina, Tam = tam };
        while (await lector.ReadAsync())
        {
            if (resultado.Items.Count == 0) resultado.Total = Mapeo.LeerTotal(lector);
            resultado.Items.Add(Mapeo.Leer<T>(lector));
        }
        return resultado;
    }

    protected async Task<TResultado> LeerVariosAsync<TResultado>(string procedimiento, Func<SqlDataReader, Task<TResultado>> lectura, params SqlParameter[] parametros)
    {
        await using var conexion = new SqlConnection(_cadena);
        await using var comando = Comando(conexion, procedimiento, parametros);
        await conexion.OpenAsync();
        await using var lector = await comando.ExecuteReaderAsync();
        return await lectura(lector);
    }

    protected async Task<object?> EscalarAsync(string procedimiento, params SqlParameter[] parametros)
    {
        await using var conexion = new SqlConnection(_cadena);
        await using var comando = Comando(conexion, procedimiento, parametros);
        await conexion.OpenAsync();
        return await comando.ExecuteScalarAsync();
    }

    protected async Task EjecutarAsync(string procedimiento, IEnumerable<SqlParameter> parametros)
    {
        await using var conexion = new SqlConnection(_cadena);
        await using var comando = Comando(conexion, procedimiento, parametros);
        await conexion.OpenAsync();
        await comando.ExecuteNonQueryAsync();
    }

    protected async Task<ResultadoOperacion> EjecutarOkAsync(string procedimiento, string? salidaId, params SqlParameter[] parametros)
    {
        var ok = Salida("@Ok", SqlDbType.Bit);
        var mensaje = Salida("@Mensaje", SqlDbType.NVarChar, 300);
        var id = salidaId is null ? null : Salida(salidaId, SqlDbType.Int);
        var todos = new List<SqlParameter>(parametros) { ok, mensaje };
        if (id is not null) todos.Add(id);
        await EjecutarAsync(procedimiento, todos);
        return new ResultadoOperacion(ok.Value is bool b && b, mensaje.Value as string ?? string.Empty, id?.Value is int i ? i : 0);
    }

    protected static DataTable TablaItems(string columnaId, IEnumerable<ItemDto> items, Type tipoCantidad)
    {
        var tabla = new DataTable();
        tabla.Columns.Add(columnaId, typeof(int));
        tabla.Columns.Add("Cantidad", tipoCantidad);
        foreach (var item in items)
            tabla.Rows.Add(item.Id, tipoCantidad == typeof(short) ? (object)(short)item.Cantidad : item.Cantidad);
        return tabla;
    }
}
