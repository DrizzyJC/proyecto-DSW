(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };

    function fila(r) {
        const total = r.costoFinal !== null && r.costoFinal !== undefined ? r.costoFinal : r.totalEstimado;
        const saldo = Math.max(0, (r.costoFinal || 0) - r.montoAnticipo);
        const acciones = [];
        if (r.idEstado === 1 || r.idEstado === 2) acciones.push('<li><button class="dropdown-item js-accion" data-accion="cancelar" data-id="' + r.idReserva + '"><i class="bi bi-x-circle me-2"></i>Cancelar</button></li>');
        if (r.idEstado === 4) acciones.push('<li><button class="dropdown-item js-accion" data-accion="pagar" data-id="' + r.idReserva + '" data-saldo="' + saldo + '"><i class="bi bi-credit-card me-2"></i>Pagar saldo (' + th.moneda(saldo) + ')</button></li>');
        if (r.idEstado === 5 && !r.calificada) acciones.push('<li><button class="dropdown-item js-accion" data-accion="calificar" data-id="' + r.idReserva + '"><i class="bi bi-star me-2"></i>Calificar</button></li>');
        if (r.idEstado >= 5) acciones.push('<li><button class="dropdown-item js-accion" data-accion="repetir" data-id="' + r.idReserva + '"><i class="bi bi-arrow-repeat me-2"></i>Contratar de nuevo</button></li>');
        if (r.idEstado >= 2) acciones.push('<li><a class="dropdown-item" href="/Reclamo/Nuevo?idReserva=' + r.idReserva + '"><i class="bi bi-flag me-2"></i>Reportar un problema</a></li>');
        return '<tr><td class="fw-semibold">' + th.esc(r.numeroReserva) + '</td><td>' + th.fecha(r.fecha) + '</td><td>' + th.hora(r.horaInicio) + '</td><td>' + th.esc(r.tecnico) + '</td>' +
            '<td>' + th.estado(r.estado) + '</td><td class="text-end">' + th.moneda(total) + '</td>' +
            '<td class="text-end text-nowrap"><a class="btn btn-outline-primary btn-sm" href="/Reserva/Detalle/' + r.idReserva + '">Ver</a> ' +
            (acciones.length ? '<div class="dropdown d-inline-block"><button class="btn btn-outline-secondary btn-sm" data-bs-toggle="dropdown" aria-expanded="false"><i class="bi bi-three-dots"></i></button><ul class="dropdown-menu dropdown-menu-end">' + acciones.join('') + '</ul></div>' : '') + '</td></tr>';
    }

    async function cargar() {
        const $t = $('#tablaReservas');
        $t.html('<tr><td colspan="7"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/Reserva/Listar', {
            estados: $('#estados').val() || null, idEspecialidad: $('#idEspecialidad').val() || null,
            desde: $('#desde').val() || null, hasta: $('#hasta').val() || null, pagina: estado.pagina, tam: estado.tam
        });
        if (!r.items.length) { $t.html('<tr><td colspan="7"><div class="th-vacio"><i class="bi bi-calendar-x"></i>No tienes reservas con esos filtros.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $t.html(r.items.map(fila).join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); }
    function recargar() { estado.pagina = 1; cargar(); }

    $(function () {
        th.select2($('.js-select2'));
        th.fechaPicker('#desde');
        th.fechaPicker('#hasta');
        $('#estados, #idEspecialidad, #desde, #hasta').on('change', recargar);
        $('#btnLimpiar').on('click', function () {
            $('#estados').val('');
            $('#idEspecialidad').val('').trigger('change.select2');
            ['#desde', '#hasta'].forEach((s) => { const p = document.querySelector(s)._flatpickr; if (p) p.clear(); });
            recargar();
        });

        $('#tablaReservas').on('click', '.js-accion', async function () {
            const id = Number($(this).data('id'));
            const accion = $(this).data('accion');
            let hecho = false;
            if (accion === 'cancelar') hecho = await th.reserva.cancelar(id, false);
            else if (accion === 'pagar') hecho = await th.reserva.pagarSaldo(id, Number($(this).data('saldo')));
            else if (accion === 'calificar') hecho = await th.reserva.calificar(id);
            else if (accion === 'repetir') await th.reserva.contratarDeNuevo(id);
            if (hecho) cargar();
        });
        cargar();
    });
})(jQuery);
