(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };

    function fila(r) {
        const importe = r.costoFinal !== null && r.costoFinal !== undefined ? r.costoFinal : r.totalEstimado;
        return '<tr><td class="fw-semibold">' + th.esc(r.numeroReserva) + '</td><td>' + th.fecha(r.fecha) + '</td><td>' + th.hora(r.horaInicio) + '</td><td>' + th.esc(r.cliente) + '</td><td>' + th.esc(r.tecnico) + '</td>' +
            '<td>' + th.esc(r.distrito) + '</td><td>' + th.estado(r.estado) + '</td><td class="text-end">' + th.moneda(importe) + '</td>' +
            '<td class="text-end text-nowrap"><a class="btn btn-outline-primary btn-sm" href="/Reserva/Detalle/' + r.idReserva + '">Ver</a>' +
            (r.idEstado === 1 || r.idEstado === 2 ? ' <button type="button" class="btn btn-outline-danger btn-sm js-cancelar" data-id="' + r.idReserva + '" title="Cancelar"><i class="bi bi-x-circle"></i></button>' : '') + '</td></tr>';
    }

    async function cargar() {
        const $t = $('#tablaReservas');
        $t.html('<tr><td colspan="9"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/ReservaAdmin/Listar', {
            buscar: $('#buscar').val() || null, estados: $('#estados').val() || null, idEspecialidad: $('#idEspecialidad').val() || null,
            idDistrito: $('#idDistrito').val() || null, desde: $('#desde').val() || null, hasta: $('#hasta').val() || null, pagina: estado.pagina, tam: estado.tam
        });
        $('#montoTotal').text(th.moneda(r.items.length ? r.items[0].montoTotal : 0));
        if (!r.items.length) { $t.html('<tr><td colspan="9"><div class="th-vacio"><i class="bi bi-calendar-x"></i>No hay reservas con esos filtros.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $t.html(r.items.map(fila).join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); }
    function recargar() { estado.pagina = 1; cargar(); }

    $(function () {
        th.select2($('.js-select2'));
        th.fechaPicker('#desde');
        th.fechaPicker('#hasta');
        $('#estados, #idEspecialidad, #idDistrito, #desde, #hasta').on('change', recargar);
        $('#buscar').on('input', th.consultaDebounce(recargar, 400));
        $('#filtros').on('submit', (e) => e.preventDefault());
        $('#btnLimpiar').on('click', function () {
            $('#buscar').val(''); $('#estados').val('');
            $('#idEspecialidad, #idDistrito').val('').trigger('change.select2');
            ['#desde', '#hasta'].forEach((s) => { const p = document.querySelector(s)._flatpickr; if (p) p.clear(); });
            recargar();
        });
        $('#tablaReservas').on('click', '.js-cancelar', async function () {
            if (await th.reserva.cancelar(Number($(this).data('id')), true)) cargar();
        });
        cargar();
    });
})(jQuery);
