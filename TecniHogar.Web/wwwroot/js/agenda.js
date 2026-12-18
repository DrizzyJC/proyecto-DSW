(function ($) {
    'use strict';

    $(function () {
        const elemento = document.getElementById('calendario');
        if (!elemento || !window.FullCalendar) return;
        const calendario = new FullCalendar.Calendar(elemento, {
            locale: 'es', initialView: window.innerWidth < 768 ? 'timeGridDay' : 'timeGridWeek', firstDay: 1,
            headerToolbar: { left: 'prev,next today', center: 'title', right: 'dayGridMonth,timeGridWeek,timeGridDay' },
            buttonText: { today: 'Hoy', month: 'Mes', week: 'Semana', day: 'Día' },
            allDaySlot: false, slotMinTime: '06:00:00', slotMaxTime: '22:00:00', nowIndicator: true, height: 'auto', expandRows: true,
            events: async function (info, exito, fallo) {
                try {
                    const eventos = await th.get('/Agenda/Eventos', { desde: info.startStr.substring(0, 10), hasta: info.endStr.substring(0, 10) });
                    if (!Array.isArray(eventos)) { fallo(new Error(eventos.mensaje)); return; }
                    exito(eventos);
                } catch (e) { fallo(e); }
            },
            eventClick: function (info) {
                const p = info.event.extendedProps;
                if (p.tipo !== 'RESERVA') {
                    Swal.fire({ icon: 'info', title: 'Bloqueo de agenda', text: info.event.title, confirmButtonText: 'Cerrar' });
                    return;
                }
                Swal.fire({
                    title: info.event.title.split(' · ')[0], icon: 'info', showCancelButton: true, confirmButtonText: 'Ver detalle', cancelButtonText: 'Cerrar',
                    html: '<div class="text-start small"><div><strong>Cliente:</strong> ' + th.esc(p.cliente) + ' · ' + th.esc(p.telefonoCliente) + '</div>' +
                        '<div><strong>Dirección:</strong> ' + th.esc(p.direccion) + ', ' + th.esc(p.distrito) + '</div>' +
                        '<div><strong>Estado:</strong> ' + th.esc(String(p.estado).replace(/_/g, ' ')) + '</div>' +
                        '<div><strong>Total estimado:</strong> ' + th.moneda(p.totalEstimado) + '</div></div>'
                }).then((r) => { if (r.isConfirmed) window.location.href = '/Reserva/Detalle/' + p.idReserva; });
            }
        });
        calendario.render();
    });
})(jQuery);
