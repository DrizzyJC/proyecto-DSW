using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Tecnico)]
public class AgendaController : BaseController
{
    private readonly IAgendaRepository _agenda;

    public AgendaController(IAgendaRepository agenda) => _agenda = agenda;

    public IActionResult Index() => View();

    public async Task<IActionResult> Eventos(string desde, string hasta)
    {
        if (!DateTime.TryParseExact(desde, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var inicio)
            || !DateTime.TryParseExact(hasta, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fin))
            return JsonError("El rango de fechas no es válido.");
        if ((fin - inicio).TotalDays > 62) return JsonError("El rango solicitado es demasiado amplio.");
        var eventos = await _agenda.ListarAgendaAsync(IdTecnico, inicio, fin);
        return Json(eventos.Select(e =>
        {
            var dia = e.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var esReserva = e.Tipo == "RESERVA";
            return new
            {
                id = $"{e.Tipo}-{e.Id}",
                title = esReserva ? $"{e.Titulo} · {e.Cliente}" : e.Titulo,
                start = $"{dia}T{e.HoraInicio.Hora()}:00",
                end = $"{dia}T{e.HoraFin.Hora()}:00",
                color = !esReserva ? "#6c757d" : e.Estado == "EN_PROCESO" ? "#fd7e14" : "#0d6efd",
                extendedProps = new { tipo = e.Tipo, idReserva = esReserva ? e.Id : 0, e.Estado, e.Cliente, e.TelefonoCliente, e.Direccion, e.Distrito, e.Latitud, e.Longitud, e.TotalEstimado }
            };
        }));
    }
}
