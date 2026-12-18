using System.Globalization;

namespace TecniHogar.Web.Infrastructure;

public static class Formato
{
    public static string Fecha(this DateTime valor) => valor.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Fecha(this DateTime? valor) => valor.HasValue ? valor.Value.Fecha() : "—";

    public static string FechaHora(this DateTime valor) => valor.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    public static string FechaHora(this DateTime? valor) => valor.HasValue ? valor.Value.FechaHora() : "—";

    public static string Hora(this TimeSpan valor) => $"{(int)valor.TotalHours:00}:{valor.Minutes:00}";

    public static string Moneda(this decimal valor) => "S/ " + valor.ToString("N2", CultureInfo.InvariantCulture);

    public static string Moneda(this decimal? valor) => valor.HasValue ? valor.Value.Moneda() : "—";

    public static string Duracion(int minutos) => minutos % 60 == 0 ? $"{minutos / 60} h" : minutos < 60 ? $"{minutos} min" : $"{minutos / 60} h {minutos % 60} min";

    public static string Puntaje(decimal valor) => valor.ToString("0.0", CultureInfo.InvariantCulture);
}
