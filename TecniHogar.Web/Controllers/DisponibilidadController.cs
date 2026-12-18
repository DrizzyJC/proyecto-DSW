using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecniHogar.Web.Infrastructure;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Controllers;

[Authorize(Roles = Roles.Tecnico)]
public class DisponibilidadController : BaseController
{
    private readonly IAgendaRepository _agenda;

    public DisponibilidadController(IAgendaRepository agenda) => _agenda = agenda;

    public IActionResult Index() => View();

    public async Task<IActionResult> Listar() => Json(new
    {
        franjas = (await _agenda.ListarDisponibilidadAsync(IdTecnico))
            .Select(f => new { f.IdDisponibilidad, f.DiaSemana, horaInicio = f.HoraInicio.Hora(), horaFin = f.HoraFin.Hora() }),
        bloqueos = (await _agenda.ListarBloqueosAsync(IdTecnico))
            .Select(b => new { b.IdBloqueo, fecha = b.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), horaInicio = b.HoraInicio.Hora(), horaFin = b.HoraFin.Hora(), b.Motivo })
    });

    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] DisponibilidadRequest solicitud)
    {
        if (!Hora(solicitud.HoraInicio, out var inicio) || !Hora(solicitud.HoraFin, out var fin)) return JsonError("Ingresa horas válidas (HH:mm).");
        return JsonResultado(await _agenda.GuardarDisponibilidadAsync(IdTecnico, solicitud.IdDisponibilidad, solicitud.DiaSemana, inicio, fin));
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar([FromBody] DisponibilidadRequest solicitud) =>
        JsonResultado(await _agenda.EliminarDisponibilidadAsync(IdTecnico, solicitud.IdDisponibilidad));

    [HttpPost]
    public async Task<IActionResult> Bloquear([FromBody] BloqueoRequest solicitud)
    {
        if (!DateTime.TryParseExact(solicitud.Fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            return JsonError("Selecciona una fecha válida.");
        if (!Hora(solicitud.HoraInicio, out var inicio) || !Hora(solicitud.HoraFin, out var fin)) return JsonError("Ingresa horas válidas (HH:mm).");
        return JsonResultado(await _agenda.GuardarBloqueoAsync(IdTecnico, fecha, inicio, fin, solicitud.Motivo));
    }

    [HttpPost]
    public async Task<IActionResult> EliminarBloqueo(int id) => JsonResultado(await _agenda.EliminarBloqueoAsync(IdTecnico, id));

    private static bool Hora(string? valor, out TimeSpan hora) =>
        TimeSpan.TryParseExact(valor, @"hh\:mm", CultureInfo.InvariantCulture, out hora);
}
