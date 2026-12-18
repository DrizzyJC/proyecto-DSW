(function ($) {
    'use strict';

    const estado = { tipo: 'S', pagina: 1, tam: 12 };

    function parametros() {
        return {
            buscar: $('#buscar').val(), idEspecialidad: $('#idEspecialidad').val() || null,
            precioMin: $('#precioMin').val() || null, precioMax: $('#precioMax').val() || null,
            orden: $('#orden').val(), pagina: estado.pagina, tam: estado.tam
        };
    }

    function tarjeta(i) {
        const esServicio = estado.tipo === 'S';
        const id = esServicio ? i.idServicio : i.idMaterial;
        const precio = esServicio ? i.precioBase : i.precioUnitario;
        const agotado = !esServicio && i.agotado;
        const maximo = esServicio ? 10 : Math.max(1, i.stock);
        const detalle = esServicio
            ? '<i class="bi bi-clock"></i> ' + th.duracion(i.duracionMinutos)
            : (agotado ? '<span class="text-danger">Agotado</span>' : '<i class="bi bi-box"></i> Stock: ' + i.stock + ' ' + th.esc(i.unidadMedida));
        return '<div class="col-md-6 col-xl-4"><div class="th-card th-card-hover h-100 p-3 d-flex flex-column">' +
            '<div class="d-flex gap-3"><span class="th-icono-circulo"><i class="bi ' + th.esc(i.icono || 'bi-tools') + '"></i></span>' +
            '<div><div class="fw-semibold">' + th.esc(i.nombre) + '</div><small class="text-muted">' + th.esc(i.especialidad) + (esServicio ? '' : ' · ' + th.esc(i.codigo)) + '</small></div></div>' +
            '<p class="small th-subtitulo my-2 flex-grow-1">' + th.esc(i.descripcion || '') + '</p>' +
            '<div class="d-flex justify-content-between align-items-center mb-2"><span class="fs-5 fw-bold">' + th.moneda(precio) + (esServicio ? '' : '<small class="text-muted fs-6"> / ' + th.esc(i.unidadMedida) + '</small>') + '</span>' +
            '<small class="text-muted">' + detalle + '</small></div>' +
            '<div class="input-group input-group-sm"><input type="number" class="form-control th-cantidad js-cantidad" value="1" min="1" max="' + maximo + '"' + (agotado ? ' disabled' : '') + '>' +
            '<button type="button" class="btn btn-primary js-agregar" data-id="' + id + '"' + (agotado ? ' disabled' : '') + '><i class="bi bi-cart-plus"></i> Agregar</button></div>' +
            '</div></div>';
    }

    async function cargar() {
        const $c = $('#resultadosCatalogo');
        th.cargando($c);
        const r = await th.get(estado.tipo === 'S' ? '/Catalogo/Servicios' : '/Catalogo/Materiales', parametros());
        if (!r.items.length) { th.vacio($c, 'No encontramos resultados con esos filtros.', 'bi-search'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $c.html(r.items.map(tarjeta).join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); window.scrollTo({ top: 0, behavior: 'smooth' }); }
    function recargar() { estado.pagina = 1; cargar(); }

    $(function () {
        th.select2($('.js-select2'));
        $('#buscar').on('input', th.consultaDebounce(recargar, 400));
        $('#idEspecialidad, #orden, #precioMin, #precioMax').on('change', recargar);

        $('#pestanasCatalogo').on('click', 'button', function () {
            $('#pestanasCatalogo button').removeClass('active');
            $(this).addClass('active');
            estado.tipo = $(this).data('tipo');
            $('#opcionDuracion').prop('hidden', estado.tipo !== 'S').prop('disabled', estado.tipo !== 'S');
            if (estado.tipo !== 'S' && $('#orden').val() === 'DURACION') $('#orden').val('NOMBRE');
            recargar();
        });

        $('#resultadosCatalogo').on('click', '.js-agregar', async function () {
            const $tarjeta = $(this).closest('.th-card');
            const cantidad = parseInt($tarjeta.find('.js-cantidad').val(), 10) || 1;
            await th.carrito.agregar(estado.tipo, $(this).data('id'), cantidad);
        });

        cargar();
    });
})(jQuery);
