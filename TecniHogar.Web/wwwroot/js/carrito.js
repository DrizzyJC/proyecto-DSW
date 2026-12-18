(function ($) {
    'use strict';

    let cotizacion = null;

    function filaServicio(s) {
        return '<div class="th-carrito-item d-flex flex-wrap align-items-center gap-3' + (s.activo ? '' : ' opacity-50') + '">' +
            '<div class="flex-grow-1"><div class="fw-semibold">' + th.esc(s.nombre) + (s.activo ? '' : ' <span class="badge text-bg-secondary">No disponible</span>') + '</div>' +
            '<small class="text-muted">' + th.esc(s.especialidad) + ' · ' + th.duracion(s.duracionMinutos) + ' · ' + th.moneda(s.precioUnitario) + ' c/u</small></div>' +
            '<input type="number" class="form-control form-control-sm th-cantidad js-cantidad" min="1" max="10" value="' + s.cantidad + '" data-tipo="S" data-id="' + s.idServicio + '">' +
            '<div class="text-end th-importe">' + th.moneda(s.subtotal) + '</div>' +
            '<button type="button" class="btn btn-outline-danger btn-sm js-quitar" data-tipo="S" data-id="' + s.idServicio + '" title="Quitar"><i class="bi bi-x-lg"></i></button></div>';
    }

    function filaMaterial(m) {
        return '<div class="th-carrito-item d-flex flex-wrap align-items-center gap-3' + (m.activo ? '' : ' opacity-50') + '">' +
            '<div class="flex-grow-1"><div class="fw-semibold">' + th.esc(m.nombre) + (m.activo ? '' : ' <span class="badge text-bg-secondary">No disponible</span>') + '</div>' +
            '<small class="text-muted">' + th.esc(m.codigo) + ' · ' + th.moneda(m.precioUnitario) + ' / ' + th.esc(m.unidadMedida) + ' · stock ' + m.stock + '</small></div>' +
            '<input type="number" class="form-control form-control-sm th-cantidad js-cantidad" min="1" max="' + Math.max(1, m.stock) + '" value="' + m.cantidad + '" data-tipo="M" data-id="' + m.idMaterial + '">' +
            '<div class="text-end th-importe">' + th.moneda(m.subtotal) + '</div>' +
            '<button type="button" class="btn btn-outline-danger btn-sm js-quitar" data-tipo="M" data-id="' + m.idMaterial + '" title="Quitar"><i class="bi bi-x-lg"></i></button></div>';
    }

    function bloqueTecnico(carrito) {
        if (carrito && carrito.nombreTecnico) {
            return '<div class="d-flex justify-content-between align-items-center"><div><i class="bi bi-person-check-fill text-primary"></i> <strong>' + th.esc(carrito.nombreTecnico) + '</strong>' +
                (carrito.fecha ? '<div class="small text-muted">' + th.fecha(carrito.fecha) + (carrito.hora ? ' · ' + th.esc(carrito.hora) : '') + '</div>' : '') + '</div>' +
                '<button type="button" class="btn btn-link btn-sm" id="btnCambiarTecnico">Cambiar</button></div>';
        }
        return '<p class="small text-muted mb-2">Aún no elegiste un técnico.</p><a class="btn btn-outline-primary btn-sm" href="/Tecnico/Buscar"><i class="bi bi-search"></i> Elegir técnico</a>';
    }

    async function cargar() {
        cotizacion = await th.post('/Carrito/Cotizar', { idDistrito: $('#idDistrito').val() || null });
        const vacio = !cotizacion.servicios.length && !cotizacion.materiales.length;
        const $items = $('#itemsCarrito');
        if (vacio) {
            th.vacio($items, 'Tu carrito está vacío. Explora el catálogo para agregar servicios.', 'bi-cart');
            $('#totalesCarrito').empty();
            $('#btnContinuar').addClass('disabled');
        } else {
            $items.html('<h2 class="h6 text-uppercase text-muted">Servicios</h2>' + (cotizacion.servicios.map(filaServicio).join('') || '<p class="text-muted small">Agrega al menos un servicio.</p>') +
                (cotizacion.materiales.length ? '<h2 class="h6 text-uppercase text-muted mt-3">Materiales</h2>' + cotizacion.materiales.map(filaMaterial).join('') : ''));
            $('#totalesCarrito').html(th.cotizacionHtml(cotizacion));
            $('#btnContinuar').toggleClass('disabled', !cotizacion.servicios.some((s) => s.activo));
        }
        if (!cotizacion.ok) th.aviso(cotizacion.mensaje);
        const carrito = await $.ajax({ url: '/Carrito/Estado', dataType: 'json', suprimirErrores: true }).catch(() => null);
        $('#bloqueTecnico').html(bloqueTecnico(carrito));
        $('#btnContinuar').text(carrito && carrito.nombreTecnico ? 'Continuar con la reserva' : 'Elegir técnico y continuar')
            .attr('href', carrito && carrito.nombreTecnico ? '/Reserva/Checkout' : '/Tecnico/Buscar');
        th.carrito.refrescar();
    }

    $(function () {
        th.select2($('.js-select2'));
        $('#idDistrito').on('change', cargar);

        $('#itemsCarrito').on('change', '.js-cantidad', async function () {
            const r = await th.post('/Carrito/Actualizar', { tipo: $(this).data('tipo'), id: $(this).data('id'), cantidad: parseInt($(this).val(), 10) || 1 });
            if (!r.ok) th.error(r.mensaje); else if (r.mensaje && r.mensaje.indexOf('ajust') >= 0) th.aviso(r.mensaje);
            cargar();
        });
        $('#itemsCarrito').on('click', '.js-quitar', async function () {
            await th.post('/Carrito/Quitar', { tipo: $(this).data('tipo'), id: $(this).data('id') });
            cargar();
        });
        $('#btnVaciar').on('click', async function () {
            if (!(await th.confirmar('¿Vaciar el carrito?', 'Se quitarán todos los servicios y materiales.', 'Sí, vaciar', 'warning'))) return;
            await th.post('/Carrito/Vaciar', {});
            cargar();
        });
        $('#bloqueTecnico').on('click', '#btnCambiarTecnico', async function () {
            await th.post('/Carrito/QuitarTecnico', {});
            cargar();
        });
        cargar();
    });
})(jQuery);
