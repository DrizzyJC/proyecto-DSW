using System.Security.Cryptography;

namespace TecniHogar.Web.Services;

public record ResultadoPago(bool Aprobado, string Mensaje, string Metodo, string NumeroOperacion, string? UltimosDigitos);

public interface IPagoService
{
    Task<ResultadoPago> AutorizarAnticipoAsync(decimal monto, string metodo, string? ultimosDigitos);
    Task<ResultadoPago> AutorizarSaldoAsync(decimal monto, string metodo, string? ultimosDigitos);
}

public class PagoSimuladoService : IPagoService
{
    private static readonly HashSet<string> MetodosEnLinea = new(StringComparer.Ordinal) { "TARJETA", "YAPE", "PLIN" };

    public Task<ResultadoPago> AutorizarAnticipoAsync(decimal monto, string metodo, string? ultimosDigitos) =>
        AutorizarAsync(monto, metodo, ultimosDigitos);

    public Task<ResultadoPago> AutorizarSaldoAsync(decimal monto, string metodo, string? ultimosDigitos) =>
        AutorizarAsync(monto, metodo, ultimosDigitos);

    private static async Task<ResultadoPago> AutorizarAsync(decimal monto, string metodo, string? ultimosDigitos)
    {
        await Task.Delay(250);
        var digitos = string.IsNullOrWhiteSpace(ultimosDigitos) ? null : ultimosDigitos.Trim();
        if (!MetodosEnLinea.Contains(metodo))
            return Rechazo("Selecciona un método de pago válido (tarjeta, Yape o Plin).", metodo, digitos);
        if (monto <= 0) return Rechazo("El monto a pagar no es válido.", metodo, digitos);
        if (digitos is not null && (digitos.Length != 4 || !digitos.All(char.IsDigit)))
            return Rechazo("Los últimos dígitos deben ser exactamente cuatro números.", metodo, digitos);
        if (metodo == "TARJETA" && digitos is null) return Rechazo("Ingresa los datos de la tarjeta.", metodo, digitos);
        if (metodo == "TARJETA" && digitos == "0000")
            return Rechazo("Pago rechazado por la entidad emisora (simulación). Prueba con otra tarjeta o método.", metodo, digitos);
        var operacion = $"SIM-{DateTime.Now:yyMMddHHmmss}-{RandomNumberGenerator.GetInt32(1000, 10000)}";
        return new ResultadoPago(true, "Pago aprobado.", metodo, operacion, digitos);
    }

    private static ResultadoPago Rechazo(string mensaje, string metodo, string? digitos) =>
        new(false, mensaje, metodo, string.Empty, digitos);
}
