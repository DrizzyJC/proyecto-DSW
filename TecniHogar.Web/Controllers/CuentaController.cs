using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

namespace TecniHogar.Web.Controllers;

public class CuentaController : BaseController
{
    private readonly IAuthService _auth;
    private readonly IUbicacionRepository _ubicacion;
    private readonly IEspecialidadRepository _especialidades;

    public CuentaController(IAuthService auth, IUbicacionRepository ubicacion, IEspecialidadRepository especialidades)
    {
        _auth = auth;
        _ubicacion = ubicacion;
        _especialidades = especialidades;
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginVM modelo)
    {
        if (!ModelState.IsValid) return View(modelo);
        var resultado = await _auth.IniciarSesionAsync(modelo.Correo, modelo.Clave);
        if (!resultado.Ok || resultado.Usuario is null)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            modelo.Clave = string.Empty;
            return View(modelo);
        }
        HttpContext.Session.Clear();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, _auth.CrearPrincipal(resultado.Usuario));
        if (!string.IsNullOrEmpty(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl)) return LocalRedirect(modelo.ReturnUrl);
        return RedirectToAction("Index", "Inicio");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Inicio");
    }

    [AllowAnonymous]
    public async Task<IActionResult> RegistroCliente()
    {
        await CargarCombosAsync();
        return View(new RegistroClienteVM());
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> RegistrarCliente(RegistroClienteVM modelo)
    {
        if (ModelState.IsValid)
        {
            var resultado = await _auth.RegistrarClienteAsync(modelo);
            if (resultado.Ok)
            {
                TempData["Exito"] = "Tu cuenta fue creada. Ya puedes iniciar sesión.";
                return RedirectToAction(nameof(Login));
            }
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }
        modelo.Clave = modelo.ConfirmarClave = string.Empty;
        await CargarCombosAsync();
        return View("RegistroCliente", modelo);
    }

    [AllowAnonymous]
    public async Task<IActionResult> RegistroTecnico()
    {
        await CargarCombosAsync();
        return View(new RegistroTecnicoVM());
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> RegistrarTecnico(RegistroTecnicoVM modelo)
    {
        if (ModelState.IsValid)
        {
            var resultado = await _auth.RegistrarTecnicoAsync(modelo);
            if (resultado.Ok)
            {
                TempData["Exito"] = "Tu cuenta fue creada. Inicia sesión y sube tus documentos para iniciar la verificación.";
                return RedirectToAction(nameof(Login));
            }
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
        }
        modelo.Clave = modelo.ConfirmarClave = string.Empty;
        await CargarCombosAsync();
        return View("RegistroTecnico", modelo);
    }

    [Authorize]
    public IActionResult CambiarClave() => View(new CambiarClaveVM());

    [HttpPost, Authorize]
    public async Task<IActionResult> CambiarClave(CambiarClaveVM modelo)
    {
        if (!ModelState.IsValid) return View(modelo);
        var resultado = await _auth.CambiarClaveAsync(IdUsuario, User.ObtenerCorreo(), modelo.ClaveActual, modelo.ClaveNueva);
        if (!resultado.Ok)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(new CambiarClaveVM());
        }
        TempData["Exito"] = resultado.Mensaje;
        return RedirectToAction(nameof(CambiarClave));
    }

    private async Task CargarCombosAsync()
    {
        ViewBag.Departamentos = await _ubicacion.DepartamentosAsync();
        ViewBag.Distritos = await _ubicacion.DistritosComboAsync(null, false);
        ViewBag.DistritosCobertura = await _ubicacion.DistritosComboAsync(null, true);
        ViewBag.Especialidades = await _especialidades.ComboAsync();
    }
}
