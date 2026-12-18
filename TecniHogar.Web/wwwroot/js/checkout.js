(function ($) {
    'use strict';

    const $raiz = $('#checkout');
    const idTecnico = Number($raiz.data('tecnico'));
    let duracion = Number($raiz.data('duracion')) || 60;
    const seleccion = { fecha: null, hora: null };
    let procesando = false;

    async function cargarHorarios(fecha, horaPreferida) {
        const $c = $('#horariosLibres');
        seleccion.fecha = fecha;
        seleccion.hora = null;
        th.cargando($c, 'Buscando horarios...');
        const r = await th.get('/Tecnico/Horarios', { idTecnico: idTecnico, fecha: fecha, duracion: duracion });
        if (r.ok === false) { th.vacio($c, r.mensaje, 'bi-exclamation-circle'); return; }
        if (!r.horarios.length) { th.vacio($c, 'No hay horarios libres ese día. Prueba con otra fecha.', 'bi-calendar-x'); return; }
        $c.html(r.horarios.map((h) => '<button type="button" class="btn btn-outline-primary btn-sm th-horario js-horario" data-hora="' + h.inicio + '">' + h.inicio + ' - ' + h.fin + '</button>').join(''));
        if (horaPreferida) {
            const $boton = $c.find('.js-horario[data-hora="' + horaPreferida + '"]');
            if ($boton.length) { $boton.addClass('active'); seleccion.hora = horaPreferida; }
        }
    }

    async function recalcular() {
        const cot = await th.post('/Carrito/Cotizar', { idDistrito: $('#idDistrito').val() || null });
        if (!cot.ok) th.error(cot.mensaje);
        $('#totalesCheckout').html(th.cotizacionHtml(cot));
        $('#montoAnticipo').text(th.moneda(cot.anticipo));
        if (cot.duracionMinutos && cot.duracionMinutos !== duracion) {
            duracion = cot.duracionMinutos;
            if (seleccion.fecha) cargarHorarios(seleccion.fecha, seleccion.hora);
        }
    }

    async function confirmar() {
        if (procesando) return;
        if (!seleccion.fecha || !seleccion.hora) { th.error('Elige el día y el horario del servicio.'); return; }
        if (!String($('#direccion').val() || '').trim()) { th.error('Ingresa la dirección del servicio.'); $('#direccion').focus(); return; }
        const pago = th.pago.leer($('#pagoCampos .js-pago'));
        if (!pago.ok) { th.error(pago.mensaje); return; }
        const confirmado = await th.confirmar('Confirmar reserva', 'Se cobrará el anticipo de <strong>' + $('#montoAnticipo').text() + '</strong> con ' + pago.metodo.toLowerCase() + '.', 'Pagar y reservar', 'question');
        if (!confirmado) return;

        procesando = true;
        const $boton = $('#btnConfirmar').prop('disabled', true);
        try {
            const r = await th.post('/Reserva/Confirmar', {
                idTecnico: idTecnico, fecha: seleccion.fecha, hora: seleccion.hora, idDistrito: $('#idDistrito').val(),
                direccion: $('#direccion').val().trim(), referencia: $('#referencia').val().trim(), observaciones: $('#observaciones').val().trim(),
                latitud: th.num($('#latitud').val()), longitud: th.num($('#longitud').val()), metodo: pago.metodo, ultimosDigitos: pago.ultimosDigitos
            });
            if (r.ok) {
                await Swal.fire({ icon: 'success', title: '¡Reserva registrada!', html: 'Tu número de reserva es <strong>' + th.esc(r.numero) + '</strong>.<br>El técnico responderá tu solicitud en las próximas horas.', confirmButtonText: 'Ver comprobante' });
                window.location.href = r.url;
                return;
            }
            th.error(r.mensaje);
            if (r.horarioOcupado) cargarHorarios(seleccion.fecha, null);
        } finally {
            procesando = false;
            $boton.prop('disabled', false);
        }
    }

    $(function () {
        th.select2($('.js-select2'));
        th.pago.activar($('#pagoCampos').html(th.pago.html(['TARJETA', 'YAPE', 'PLIN'])).find('.js-pago'));

        const preferida = { fecha: $raiz.data('fecha'), hora: $raiz.data('hora') };
        th.fechaPicker('#fechaServicio', {
            minDate: String($raiz.data('min')), maxDate: String($raiz.data('max')),
            defaultDate: preferida.fecha || null,
            onChange: (fechas, texto) => { if (texto) cargarHorarios(texto, null); }
        });
        if (preferida.fecha) cargarHorarios(String(preferida.fecha), preferida.hora ? String(preferida.hora) : null);

        $('#horariosLibres').on('click', '.js-horario', function () {
            $('.js-horario').removeClass('active');
            $(this).addClass('active');
            seleccion.hora = $(this).data('hora');
        });
        $('#idDistrito').on('change', recalcular);
        $('#btnConfirmar').on('click', confirmar);

        $('#btnUbicacion').on('click', function () {
            if (!navigator.geolocation) { th.aviso('Tu navegador no permite obtener la ubicación.'); return; }
            navigator.geolocation.getCurrentPosition(function (pos) {
                $('#latitud').val(pos.coords.latitude.toFixed(6));
                $('#longitud').val(pos.coords.longitude.toFixed(6));
                th.ok('Ubicación registrada para el técnico.');
            }, function () { th.aviso('No pudimos obtener tu ubicación.'); }, { enableHighAccuracy: true, timeout: 10000 });
        });
    });
})(jQuery);
