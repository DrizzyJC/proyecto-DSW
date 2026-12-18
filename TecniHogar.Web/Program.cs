using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;
using TecniHogar.Web.Services;

var builder = WebApplication.CreateBuilder(args);
var produccion = !builder.Environment.IsDevelopment();
var politicaCookie = produccion ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;

builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    opciones.Filters.Add<AccesoTecnicoPendienteFilter>();
    opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddAntiforgery(opciones =>
{
    opciones.HeaderName = "RequestVerificationToken";
    opciones.Cookie.Name = "th.af";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SecurePolicy = politicaCookie;
});

builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opciones =>
{
    opciones.Cookie.Name = "th.sesion";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.IsEssential = true;
    opciones.Cookie.SecurePolicy = politicaCookie;
    opciones.IdleTimeout = TimeSpan.FromMinutes(30);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "th.auth";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SameSite = SameSiteMode.Lax;
        opciones.Cookie.SecurePolicy = politicaCookie;
        opciones.LoginPath = "/Cuenta/Login";
        opciones.AccessDeniedPath = "/Error/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opciones.SlidingExpiration = true;
        opciones.Events.OnValidatePrincipal = async contexto =>
        {
            var auth = contexto.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            var principal = contexto.Principal!;
            var estado = await auth.ObtenerEstadoAsync(principal.ObtenerIdUsuario());
            if (estado is null || estado.Estado is "SUSPENDIDO" or "INACTIVO")
            {
                contexto.RejectPrincipal();
                await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }
            var verificacion = principal.FindFirstValue(ClaimsExtensions.TipoVerificacion) ?? string.Empty;
            if (principal.FindFirstValue(ClaimsExtensions.TipoEstado) != estado.Estado || verificacion != (estado.EstadoVerificacion ?? string.Empty))
            {
                contexto.ReplacePrincipal(auth.ActualizarEstado(principal, estado));
                contexto.ShouldRenew = true;
            }
        };
        opciones.Events.OnRedirectToLogin = contexto => RedirigirONegar(contexto, StatusCodes.Status401Unauthorized);
        opciones.Events.OnRedirectToAccessDenied = contexto => RedirigirONegar(contexto, StatusCodes.Status403Forbidden);
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ITecnicoRepository, TecnicoRepository>();
builder.Services.AddScoped<IDocumentoRepository, DocumentoRepository>();
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IServicioRepository, ServicioRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<IUbicacionRepository, UbicacionRepository>();
builder.Services.AddScoped<IAgendaRepository, AgendaRepository>();
builder.Services.AddScoped<ICotizacionRepository, CotizacionRepository>();
builder.Services.AddScoped<IParametroRepository, ParametroRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IPagoRepository, PagoRepository>();
builder.Services.AddScoped<IPostventaRepository, PostventaRepository>();
builder.Services.AddScoped<INotificacionRepository, NotificacionRepository>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICotizacionService, CotizacionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPagoService, PagoSimuladoService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<INotificacionService, NotificacionService>();
builder.Services.AddScoped<IArchivoService, ArchivoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddHostedService<SolicitudVencimientoService>();

var app = builder.Build();

var cultura = CrearCultura();
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

if (produccion)
{
    app.UseExceptionHandler("/Error/Index");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.Use(async (contexto, siguiente) =>
{
    var cabeceras = contexto.Response.Headers;
    cabeceras["X-Content-Type-Options"] = "nosniff";
    cabeceras["X-Frame-Options"] = "DENY";
    cabeceras["Referrer-Policy"] = "strict-origin-when-cross-origin";
    cabeceras["Permissions-Policy"] = "geolocation=(self)";
    cabeceras["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; font-src 'self'; connect-src 'self'; " +
        "img-src 'self' data: https://tile.openstreetmap.org https://*.tile.openstreetmap.org; " +
        "frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    await siguiente();
});

app.UseStatusCodePagesWithReExecute("/Error/Index", "?codigo={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Inicio}/{action=Index}/{id?}");

app.Run();

static Task RedirigirONegar(RedirectContext<CookieAuthenticationOptions> contexto, int codigo)
{
    if (contexto.Request.Headers["X-Requested-With"] == "XMLHttpRequest") contexto.Response.StatusCode = codigo;
    else contexto.Response.Redirect(contexto.RedirectUri);
    return Task.CompletedTask;
}

static CultureInfo CrearCultura()
{
    CultureInfo cultura;
    try { cultura = (CultureInfo)new CultureInfo("es-PE").Clone(); }
    catch (CultureNotFoundException) { cultura = (CultureInfo)CultureInfo.InvariantCulture.Clone(); }
    cultura.NumberFormat.NumberDecimalSeparator = ".";
    cultura.NumberFormat.NumberGroupSeparator = ",";
    cultura.NumberFormat.CurrencyDecimalSeparator = ".";
    cultura.NumberFormat.CurrencyGroupSeparator = ",";
    return cultura;
}
