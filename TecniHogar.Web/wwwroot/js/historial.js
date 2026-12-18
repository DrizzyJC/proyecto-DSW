(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };

    function fila(r) {
        const importe = r.costoFinal !== null && r.costoFinal !== undefined ? r.costoFinal : r.totalEstimado;
        return '<tr><td class="fw-semibold">' + th.esc(r.numeroReserva) + '</td><td>' + th.fecha(r.fecha) + '</td><td>' + th.hora(r.horaInicio) + '</td><td>' + th.esc(r.cliente) + '</td>' +
            '<td>' + th.esc(r.distrito) + '</td><td>' + th.estado(r.estado) + '</td><td class="text-end">' + th.moneda(importe) + '</td>' +
            '<td>' + (r.puntuacion ? th.estrellas(r.puntuacion) : '<span class="text-muted">—</span>') + '</td>' +
            '<td class="text-end"><a class="btn btn-outline-primary btn-sm" href="/Reserva/Detalle/' + r.idReserva + '">Ver</a></td></tr>';
    }

    async function cargar() {
        const $t = $('#tablaHistorial');
        $t.html('<tr><td colspan="9"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/Historial/Listar', {
            estados: $('#estados').val() || null, idEspecialidad: $('#idEspecialidad').val() || null,
            desde: $('#desde').val() || null, hasta: $('#hasta').val() || null, pagina: estado.pagina, tam: estado.tam
        });
        $('#totalCobrado').text(th.moneda(r.items.length ? (r.items[0].totalCobrado || 0) : 0));
        if (!r.items.length) { $t.html('<tr><td colspan="9"><div class="th-vacio"><i class="bi bi-clock-history"></i>No hay servicios con esos filtros.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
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
        cargar();
    });
})(jQuery);
