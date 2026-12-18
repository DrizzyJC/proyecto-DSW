using TecniHogar.Web.Models;

namespace TecniHogar.Web.Repositories;

public interface IDashboardRepository
{
    Task<PanelAdministrador> AdministradorAsync();
    Task<PanelTecnico> TecnicoAsync(int idTecnico);
    Task<PanelCliente> ClienteAsync(int idCliente);
}

public class DashboardRepository : BaseRepository, IDashboardRepository
{
    public DashboardRepository(IConfiguration configuracion) : base(configuracion) { }

    public Task<PanelAdministrador> AdministradorAsync() =>
        LeerVariosAsync<PanelAdministrador>("usp_Dashboard_Administrador", async lector =>
        {
            var panel = new PanelAdministrador { Kpis = (await LeerListaAsync<KpiAdministrador>(lector)).FirstOrDefault() ?? new KpiAdministrador() };
            await lector.NextResultAsync();
            panel.ReservasPorDia = await LeerListaAsync<PuntoFecha>(lector);
            await lector.NextResultAsync();
            panel.ReservasPorEstado = await LeerListaAsync<PuntoEstado>(lector);
            await lector.NextResultAsync();
            panel.ServiciosTop = await LeerListaAsync<PuntoServicio>(lector);
            return panel;
        });

    public Task<PanelTecnico> TecnicoAsync(int idTecnico) =>
        LeerVariosAsync<PanelTecnico>("usp_Dashboard_Tecnico", async lector =>
        {
            var panel = new PanelTecnico { Kpis = (await LeerListaAsync<KpiTecnico>(lector)).FirstOrDefault() ?? new KpiTecnico() };
            await lector.NextResultAsync();
            panel.Proximos = await LeerListaAsync<ProximoServicio>(lector);
            return panel;
        }, P("@IdTecnico", idTecnico));

    public Task<PanelCliente> ClienteAsync(int idCliente) =>
        LeerVariosAsync<PanelCliente>("usp_Dashboard_Cliente", async lector =>
        {
            var panel = new PanelCliente { Kpis = (await LeerListaAsync<KpiCliente>(lector)).FirstOrDefault() ?? new KpiCliente() };
            await lector.NextResultAsync();
            panel.Proxima = (await LeerListaAsync<ProximoServicio>(lector)).FirstOrDefault();
            return panel;
        }, P("@IdCliente", idCliente));
}
