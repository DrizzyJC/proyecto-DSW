using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace TecniHogar.Web.Repositories;

internal static class Mapeo
{
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> Propiedades = new();

    public static T Leer<T>(SqlDataReader lector) where T : new()
    {
        var props = Propiedades.GetOrAdd(typeof(T), tipo => tipo
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase));
        var objeto = new T();
        for (var i = 0; i < lector.FieldCount; i++)
        {
            if (lector.IsDBNull(i) || !props.TryGetValue(lector.GetName(i), out var propiedad)) continue;
            propiedad.SetValue(objeto, Convertir(lector.GetValue(i), propiedad.PropertyType));
        }
        return objeto;
    }

    public static Dictionary<string, object?> LeerDiccionario(SqlDataReader lector)
    {
        var fila = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < lector.FieldCount; i++)
            fila[lector.GetName(i)] = lector.IsDBNull(i) ? null : lector.GetValue(i);
        return fila;
    }

    public static int LeerTotal(SqlDataReader lector)
    {
        for (var i = 0; i < lector.FieldCount; i++)
            if (lector.GetName(i).Equals("TotalRegistros", StringComparison.OrdinalIgnoreCase) && !lector.IsDBNull(i))
                return Convert.ToInt32(lector.GetValue(i), CultureInfo.InvariantCulture);
        return 0;
    }

    private static object? Convertir(object valor, Type destino)
    {
        var tipo = Nullable.GetUnderlyingType(destino) ?? destino;
        if (tipo.IsInstanceOfType(valor)) return valor;
        return Convert.ChangeType(valor, tipo, CultureInfo.InvariantCulture);
    }
}
