(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 20 };

    function puedeIniciar(r) {
        const inicio = new Date(String(r.fecha).substring(0, 10) + 'T' + String(r.horaInicio).substring(0, 8));
        return Date.now() >= inicio.getTime() - 30 * 60000;
    }

    function acciones(r) {
        if (r.idEstado === 2) {
            return puedeIniciar(r)
                ? '<button type="button" class="btn btn-primary btn-sm js-iniciar" data-id="' + r.idReserva + '"><i class="bi bi-play-fill"></i> Iniciar servicio</button>'
                : '<button type="button" class="btn btn-outline-secondary btn-sm" disabled title="Disponible 30 minutos antes de la hora programada"><i class="bi bi-hourglass"></i> Aún no disponible</button>';
        }
        if (r.idEstado === 3) return '<button type="button" class="btn btn-warning btn-sm js-finalizar" data-id="' + r.idReserva + '" data-total="' + r.totalEstimado + '"><i class="bi bi-flag-fill"></i> Finalizar y registrar costo</button>';
        const saldo = Math.max(0, (r.costoFinal || 0) - r.montoAnticipo);
        return '<button type="button" class="btn btn-success btn-sm js-cobrar" data-id="' + r.idReserva + '" data-saldo="' + saldo + '"><i class="bi bi-cash-coin"></i> Registrar cobro (' + th.moneda(saldo) + ')</button>';
    }

    function tarjeta(r) {
        return '<div class="col-md-6"><div class="th-card p-3 h-100">' +
            '<div class="d-flex justify-content-between align-items-start"><div><div class="fw-semibold">' + th.esc(r.numeroReserva) + '</div><div class="small text-muted"><i class="bi bi-person"></i> ' + th.esc(r.cliente) + ' · <i class="bi bi-telephone"></i> ' + th.esc(r.telefonoCliente) + '</div></div>' + th.estado(r.estado) + '</div>' +
            '<div class="small mt-2"><i class="bi bi-calendar-event"></i> ' + th.fecha(r.fecha) + ' · ' + th.hora(r.horaInicio) + ' – ' + th.hora(r.horaFin) + '<br>' +
            '<i class="bi bi-geo-alt"></i> ' + th.esc(r.direccion) + ', ' + th.esc(r.distrito) + '<br>' +
            '<i class="bi bi-cash-coin"></i> Total estimado ' + th.moneda(r.totalEstimado) + ' · Anticipo ' + th.moneda(r.montoAnticipo) +
            (r.costoFinal ? '<br><i class="bi bi-receipt"></i> Costo final ' + th.moneda(r.costoFinal) : '') + '</div>' +
            '<div class="d-flex gap-2 mt-3 align-items-center">' + acciones(r) + '<a class="btn btn-link btn-sm ms-auto" href="/Reserva/Detalle/' + r.idReserva + '">Ver detalle</a></div></div></div>';
    }

    async function cargar() {
        const $c = $('#listaServicios');
        th.cargando($c);
        const r = await th.get('/Servicio/ListarEnCurso', { pagina: estado.pagina, tam: estado.tam });
        if (!r.items.length) { th.vacio($c, 'No tienes servicios por atender en este momento.', 'bi-tools'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $c.html(r.items.map(tarjeta).join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); }

    $(function () {
        cargar();
        $('#listaServicios').on('click', '.js-iniciar', async function () {
            const id = Number($(this).data('id'));
            if (!(await th.confirmar('¿Iniciar el servicio?', 'El cliente será notificado.', 'Iniciar', 'question'))) return;
            const r = await th.post('/Servicio/Iniciar', { idReserva: id });
            if (th.resultado(r)) cargar();
        });

        $('#listaServicios').on('click', '.js-finalizar', async function () {
            const id = Number($(this).data('id'));
            const estimado = Number($(this).data('total'));
            const r = await Swal.fire({
                title: 'Finalizar el servicio', showCancelButton: true, reverseButtons: true, confirmButtonText: 'Registrar costo', cancelButtonText: 'Cancelar',
                html: '<div class="text-start"><p class="small text-muted">Total estimado: <strong>' + th.moneda(estimado) + '</strong></p>' +
                    '<label class="form-label" for="swCosto">Costo final (S/)</label><input type="number" class="form-control mb-2" id="swCosto" min="0.01" step="0.01" value="' + estimado.toFixed(2) + '">' +
                    '<label class="form-label" for="swDetalle">Detalle (obligatorio si el costo cambia)</label><textarea class="form-control" id="swDetalle" rows="3" maxlength="300"></textarea></div>',
                preConfirm: function () {
                    const costo = Number($('#swCosto').val());
                    const detalle = String($('#swDetalle').val() || '').trim();
                    if (!(costo > 0)) { Swal.showValidationMessage('Ingresa un costo final válido.'); return false; }
                    if (Math.abs(costo - estimado) > 0.001 && !detalle) { Swal.showValidationMessage('Explica la diferencia con el total estimado.'); return false; }
                    return { costo: costo, detalle: detalle };
                }
            });
            if (!r.isConfirmed) return;
            const res = await th.post('/Servicio/Finalizar', { idReserva: id, costoFinal: r.value.costo, detalle: r.value.detalle });
            if (th.resultado(res)) cargar();
        });

        $('#listaServicios').on('click', '.js-cobrar', async function () {
            const id = Number($(this).data('id'));
            const saldo = Number($(this).data('saldo'));
            const r = await Swal.fire({
                title: 'Registrar cobro', showCancelButton: true, reverseButtons: true, confirmButtonText: 'Registrar', cancelButtonText: 'Cancelar',
                html: (saldo > 0 ? '<p>Saldo cobrado al cliente: <strong>' + th.moneda(saldo) + '</strong></p>' + th.pago.html(['EFECTIVO', 'YAPE', 'PLIN'], { operacion: true })
                    : '<p>El anticipo cubre el costo final. Confirma para completar el servicio.</p>'),
                didOpen: () => { if (saldo > 0) th.pago.activar($(Swal.getHtmlContainer()).find('.js-pago')); },
                preConfirm: function () {
                    if (saldo <= 0) return { metodo: 'EFECTIVO', ultimosDigitos: null, numeroOperacion: null };
                    const datos = th.pago.leer($(Swal.getHtmlContainer()).find('.js-pago'));
                    if (!datos.ok) { Swal.showValidationMessage(datos.mensaje); return false; }
                    return datos;
                }
            });
            if (!r.isConfirmed) return;
            const res = await th.post('/Servicio/RegistrarCobro', { idReserva: id, metodo: r.value.metodo, ultimosDigitos: r.value.ultimosDigitos, numeroOperacion: r.value.numeroOperacion });
            if (th.resultado(res)) cargar();
        });
    });
})(jQuery);
