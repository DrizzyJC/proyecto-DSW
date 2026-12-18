using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

public class InicioController : BaseController
{
    private readonly IDashboardRepository _panel;

    public InicioController(IDashboardRepository panel) => _panel = panel;

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true) return View("Landing");
        var modelo = new InicioVM { Rol = User.ObtenerRol(), Pendiente = User.EsTecnicoPendiente() };
        if (modelo.Pendiente) return View(modelo);
        if (User.IsInRole(Roles.Cliente)) modelo.Cliente = await _panel.ClienteAsync(IdCliente);
        else if (User.IsInRole(Roles.Tecnico)) modelo.Tecnico = await _panel.TecnicoAsync(IdTecnico);
        else if (User.IsInRole(Roles.Administrador)) modelo.Administrador = await _panel.AdministradorAsync();
        return View(modelo);
    }

    [AllowAnonymous]
    public IActionResult Landing() => View();

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Indicadores() => Json(await _panel.AdministradorAsync());
}
