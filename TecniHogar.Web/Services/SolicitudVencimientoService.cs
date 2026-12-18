using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public class SolicitudVencimientoService : BackgroundService
{
    private readonly IServiceScopeFactory _ambitos;
    private readonly ILogger<SolicitudVencimientoService> _registro;

    public SolicitudVencimientoService(IServiceScopeFactory ambitos, ILogger<SolicitudVencimientoService> registro)
    {
        _ambitos = ambitos;
        _registro = registro;
    }

    protected override async Task ExecuteAsync(CancellationToken detener)
    {
        using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            try
            {
                using var ambito = _ambitos.CreateScope();
                await ambito.ServiceProvider.GetRequiredService<IReservaRepository>().VencerPendientesAsync();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _registro.LogError(ex, "No se pudieron vencer las solicitudes pendientes.");
            }
        }
        while (await temporizador.WaitForNextTickAsync(detener));
    }
}
