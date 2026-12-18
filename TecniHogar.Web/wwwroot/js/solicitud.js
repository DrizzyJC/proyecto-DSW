(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };

    function restante(fechaLimite) {
        const ms = new Date(fechaLimite).getTime() - Date.now();
        if (isNaN(ms)) return { texto: '—', urgente: false };
        if (ms <= 0) return { texto: 'Vencida', urgente: true };
        const min = Math.floor(ms / 60000);
        const h = Math.floor(min / 60);
        return { texto: 'Vence en ' + (h > 0 ? h + ' h ' : '') + (min % 60) + ' min', urgente: min < 120 };
    }

    function actualizarCuentas() {
        $('[data-limite]').each(function () {
            const r = restante($(this).data('limite'));
            $(this).text(r.texto).toggleClass('text-bg-danger', r.urgente).toggleClass('text-bg-warning', !r.urgente);
        });
    }

    function tarjeta(r) {
        return '<div class="col-md-6" id="sol-' + r.idReserva + '"><div class="th-card p-3 h-100">' +
            '<div class="d-flex justify-content-between align-items-start"><div><div class="fw-semibold">' + th.esc(r.numeroReserva) + '</div><div class="small text-muted"><i class="bi bi-person"></i> ' + th.esc(r.cliente) + '</div></div>' +
            '<span class="badge text-bg-warning" data-limite="' + th.esc(r.fechaLimite) + '"></span></div>' +
            '<div class="small mt-2"><i class="bi bi-calendar-event"></i> ' + th.fecha(r.fecha) + ' · ' + th.hora(r.horaInicio) + ' – ' + th.hora(r.horaFin) + '<br>' +
            '<i class="bi bi-geo-alt"></i> ' + th.esc(r.direccion) + ', ' + th.esc(r.distrito) + '<br>' +
            '<i class="bi bi-cash-coin"></i> Total estimado ' + th.moneda(r.totalEstimado) + ' · Anticipo pagado ' + th.moneda(r.montoAnticipo) + '</div>' +
            '<div class="d-flex gap-2 mt-3"><button type="button" class="btn btn-success btn-sm js-aceptar" data-id="' + r.idReserva + '"><i class="bi bi-check-lg"></i> Aceptar</button>' +
            '<button type="button" class="btn btn-outline-danger btn-sm js-rechazar" data-id="' + r.idReserva + '"><i class="bi bi-x-lg"></i> Rechazar</button>' +
            '<a class="btn btn-link btn-sm ms-auto" href="/Reserva/Detalle/' + r.idReserva + '">Ver detalle</a></div></div></div>';
    }

    async function cargar() {
        const $c = $('#listaSolicitudes');
        th.cargando($c);
        const r = await th.get('/Solicitud/Listar', { pagina: estado.pagina, tam: estado.tam });
        if (!r.items.length) { th.vacio($c, 'No tienes solicitudes pendientes.', 'bi-inbox'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $c.html(r.items.map(tarjeta).join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
        actualizarCuentas();
        const resaltado = $('#solicitudes').data('resaltado');
        if (resaltado) {
            const $t = $('#sol-' + resaltado);
            if ($t.length) { $t.addClass('th-resaltado'); $t[0].scrollIntoView({ behavior: 'smooth', block: 'center' }); }
        }
    }

    function irPagina(p) { estado.pagina = p; cargar(); }

    async function responder(id, acepta, motivo) {
        const r = await th.post('/Solicitud/Responder', { idReserva: id, acepta: acepta, motivo: motivo || null });
        if (th.resultado(r)) cargar();
    }

    $(function () {
        cargar();
        setInterval(actualizarCuentas, 30000);
        $('#listaSolicitudes').on('click', '.js-aceptar', async function () {
            const id = Number($(this).data('id'));
            if (await th.confirmar('¿Aceptar la solicitud?', 'Te comprometes a atender al cliente en la fecha y hora indicadas.', 'Sí, aceptar', 'question')) responder(id, true, null);
        });
        $('#listaSolicitudes').on('click', '.js-rechazar', async function () {
            const id = Number($(this).data('id'));
            const motivo = await th.pedirTexto({ titulo: 'Rechazar la solicitud', etiqueta: 'Indica el motivo (el cliente recibirá el reembolso del anticipo)', textoBoton: 'Rechazar', max: 200 });
            if (motivo) responder(id, false, motivo);
        });
    });
})(jQuery);
