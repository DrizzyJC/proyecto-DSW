(function ($) {
    'use strict';

    const dias = ['', 'Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado', 'Domingo'];

    function limpiarFormulario() {
        $('#idDisponibilidad').val(0);
        $('#btnGuardarFranja').text('Agregar');
    }

    async function cargar() {
        const r = await th.get('/Disponibilidad/Listar');
        let html = '';
        for (let d = 1; d <= 7; d++) {
            const franjas = r.franjas.filter((f) => f.diaSemana === d);
            html += '<div class="col-md-6 col-xl-4"><div class="border rounded p-2 h-100"><div class="fw-semibold mb-1">' + dias[d] + '</div>' +
                (franjas.length ? franjas.map((f) =>
                    '<div class="d-flex justify-content-between align-items-center small bg-body-tertiary rounded px-2 py-1 mb-1"><span>' + f.horaInicio + ' – ' + f.horaFin + '</span><span>' +
                    '<button type="button" class="btn btn-link btn-sm p-0 me-2 js-editar" data-id="' + f.idDisponibilidad + '" data-dia="' + f.diaSemana + '" data-inicio="' + f.horaInicio + '" data-fin="' + f.horaFin + '" title="Editar"><i class="bi bi-pencil"></i></button>' +
                    '<button type="button" class="btn btn-link btn-sm p-0 text-danger js-eliminar" data-id="' + f.idDisponibilidad + '" title="Eliminar"><i class="bi bi-trash"></i></button></span></div>').join('')
                    : '<div class="small text-muted">Sin atención</div>') + '</div></div>';
        }
        $('#gridSemana').html(html);
        $('#listaBloqueos').html(r.bloqueos.length ? r.bloqueos.map((b) =>
            '<div class="d-flex justify-content-between align-items-start small border-bottom py-2"><div><div class="fw-semibold">' + th.fecha(b.fecha) + ' · ' + b.horaInicio + '–' + b.horaFin + '</div>' +
            (b.motivo ? '<div class="text-muted">' + th.esc(b.motivo) + '</div>' : '') + '</div>' +
            '<button type="button" class="btn btn-link btn-sm p-0 text-danger js-quitar-bloqueo" data-id="' + b.idBloqueo + '" title="Quitar"><i class="bi bi-x-circle"></i></button></div>').join('')
            : '<div class="small text-muted">No tienes bloqueos próximos.</div>');
    }

    $(function () {
        th.fechaPicker('#bloqueoFecha', { minDate: 'today' });
        cargar();

        $('#formFranja').on('submit', async function (e) {
            e.preventDefault();
            const r = await th.post('/Disponibilidad/Guardar', {
                idDisponibilidad: Number($('#idDisponibilidad').val()) || 0, diaSemana: Number($('#diaSemana').val()),
                horaInicio: $('#franjaInicio').val(), horaFin: $('#franjaFin').val()
            });
            if (th.resultado(r)) { limpiarFormulario(); cargar(); }
        });

        $('#gridSemana').on('click', '.js-editar', function () {
            $('#idDisponibilidad').val($(this).data('id'));
            $('#diaSemana').val($(this).data('dia'));
            $('#franjaInicio').val($(this).data('inicio'));
            $('#franjaFin').val($(this).data('fin'));
            $('#btnGuardarFranja').text('Actualizar');
            $('#franjaInicio').trigger('focus');
        });

        $('#gridSemana').on('click', '.js-eliminar', async function () {
            if (!(await th.confirmar('¿Eliminar la franja?', 'Los clientes dejarán de ver esos horarios.', 'Eliminar', 'warning'))) return;
            const r = await th.post('/Disponibilidad/Eliminar', { idDisponibilidad: Number($(this).data('id')) });
            if (th.resultado(r)) { limpiarFormulario(); cargar(); }
        });

        $('#formBloqueo').on('submit', async function (e) {
            e.preventDefault();
            if (!$('#bloqueoFecha').val()) { th.error('Selecciona la fecha a bloquear.'); return; }
            const r = await th.post('/Disponibilidad/Bloquear', {
                fecha: $('#bloqueoFecha').val(), horaInicio: $('#bloqueoInicio').val(), horaFin: $('#bloqueoFin').val(), motivo: $('#bloqueoMotivo').val()
            });
            if (th.resultado(r)) { $('#bloqueoMotivo').val(''); cargar(); }
        });

        $('#listaBloqueos').on('click', '.js-quitar-bloqueo', async function () {
            const r = await th.postForm('/Disponibilidad/EliminarBloqueo/' + $(this).data('id'), {});
            if (th.resultado(r)) cargar();
        });
    });
})(jQuery);
