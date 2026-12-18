(function ($) {
    'use strict';

    const th = (window.th = {});

    th.token = function () {
        return $('#formToken input[name="__RequestVerificationToken"]').val() || $('input[name="__RequestVerificationToken"]').first().val() || '';
    };

    $(document).ajaxSend(function (evento, xhr) {
        xhr.setRequestHeader('RequestVerificationToken', th.token());
    });

    $(document).ajaxError(function (evento, xhr, opciones) {
        if (opciones.suprimirErrores || xhr.statusText === 'abort') return;
        if (xhr.status === 401) {
            window.location.href = '/Cuenta/Login?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
        } else if (xhr.status === 403) {
            th.error('No tienes permiso para realizar esta acción.');
        } else if (xhr.status === 0 || xhr.status >= 500) {
            th.error('No se pudo completar la operación. Intenta nuevamente en unos instantes.');
        }
    });

    if (window.toastr) {
        toastr.options = { positionClass: 'toast-top-right', timeOut: 4500, closeButton: true, progressBar: true, preventDuplicates: true };
    }
    if (window.flatpickr && flatpickr.l10ns && flatpickr.l10ns.es) flatpickr.localize(flatpickr.l10ns.es);

    th.ok = (mensaje) => toastr.success(mensaje);
    th.error = (mensaje) => toastr.error(mensaje);
    th.aviso = (mensaje) => toastr.warning(mensaje);
    th.resultado = function (r) {
        if (!r) return false;
        if (r.ok) th.ok(r.mensaje || 'Operación realizada.');
        else th.error(r.mensaje || 'No se pudo completar la operación.');
        return !!r.ok;
    };

    th.get = (url, parametros) => $.ajax({ url, type: 'GET', data: parametros || {}, dataType: 'json', headers: { 'X-Requested-With': 'XMLHttpRequest' } });
    th.post = (url, datos) => $.ajax({ url, type: 'POST', contentType: 'application/json; charset=utf-8', dataType: 'json', data: JSON.stringify(datos || {}) });
    th.postForm = (url, datos) => $.ajax({ url, type: 'POST', data: datos, dataType: 'json' });
    th.postArchivo = (url, formData) => $.ajax({ url, type: 'POST', data: formData, processData: false, contentType: false, dataType: 'json' });

    th.esc = (texto) => $('<div>').text(texto === null || texto === undefined ? '' : String(texto)).html();

    th.moneda = function (n) {
        if (n === null || n === undefined || n === '') return '—';
        return 'S/ ' + Number(n).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    };
    th.fecha = function (s) {
        const m = /^(\d{4})-(\d{2})-(\d{2})/.exec(s || '');
        return m ? m[3] + '/' + m[2] + '/' + m[1] : (s || '—');
    };
    th.fechaHora = function (s) {
        const m = /^(\d{4})-(\d{2})-(\d{2})[T ](\d{2}):(\d{2})/.exec(s || '');
        return m ? m[3] + '/' + m[2] + '/' + m[1] + ' ' + m[4] + ':' + m[5] : th.fecha(s);
    };
    th.hora = (s) => (s ? String(s).substring(0, 5) : '—');
    th.duracion = function (min) {
        min = Number(min) || 0;
        if (min % 60 === 0) return (min / 60) + ' h';
        return min < 60 ? min + ' min' : Math.floor(min / 60) + ' h ' + (min % 60) + ' min';
    };
    th.estado = (e) => '<span class="badge th-estado th-estado-' + th.esc(e) + '">' + th.esc(String(e || '').replace(/_/g, ' ')) + '</span>';
    th.estrellas = function (valor) {
        valor = Number(valor) || 0;
        const llenas = Math.floor(valor);
        const media = valor - llenas >= 0.5;
        let html = '';
        for (let i = 1; i <= 5; i++) {
            if (i <= llenas) html += '<i class="bi bi-star-fill"></i>';
            else if (i === llenas + 1 && media) html += '<i class="bi bi-star-half"></i>';
            else html += '<i class="bi bi-star"></i>';
        }
        return '<span class="th-estrellas">' + html + '</span>';
    };
    th.iniciales = (nombre) => String(nombre || '?').trim().split(/\s+/).slice(0, 2).map((p) => p.charAt(0).toUpperCase()).join('');
    th.num = (valor) => (valor === '' || valor === null || valor === undefined ? null : Number(valor));

    th.cotizacionHtml = function (c) {
        const fila = (etiqueta, valor, clase) => '<div class="d-flex justify-content-between' + (clase ? ' ' + clase : '') + '"><span>' + etiqueta + '</span><span>' + valor + '</span></div>';
        return fila('Subtotal', th.moneda(c.subtotal)) + fila('Cargo por desplazamiento', th.moneda(c.cargoDesplazamiento)) +
            fila('IGV (' + Number(c.igvPorcentaje) + '%)', th.moneda(c.igv)) +
            fila('Total', th.moneda(c.total), 'fs-5 fw-bold border-top pt-2 mt-2') +
            fila('Anticipo (' + Number(c.anticipoPorcentaje) + '%)', th.moneda(c.anticipo), 'text-primary fw-semibold') +
            fila('Saldo al finalizar (estimado)', th.moneda(c.total - c.anticipo), 'text-muted small') +
            fila('Duración estimada', th.duracion(c.duracionMinutos), 'text-muted small');
    };

    th.cargando = ($contenedor, texto) =>
        $contenedor.html('<div class="th-cargando"><div class="spinner-border spinner-border-sm text-primary" role="status"></div><span>' + th.esc(texto || 'Cargando...') + '</span></div>');
    th.vacio = ($contenedor, mensaje, icono) =>
        $contenedor.html('<div class="th-vacio"><i class="bi ' + (icono || 'bi-inbox') + '"></i>' + th.esc(mensaje || 'No hay registros para mostrar.') + '</div>');

    th.paginacion = function (id, total, pagina, tam, alCambiar) {
        const $lista = $('#' + id + 'Lista');
        const $info = $('#' + id + 'Info');
        const paginas = Math.max(1, Math.ceil(total / tam));
        if (total === 0) { $lista.empty(); $info.text(''); return; }
        const desde = (pagina - 1) * tam + 1;
        const hasta = Math.min(total, pagina * tam);
        $info.text('Mostrando ' + desde + '–' + hasta + ' de ' + total);
        const item = (texto, destino, activo, deshabilitado) =>
            '<li class="page-item' + (activo ? ' active' : '') + (deshabilitado ? ' disabled' : '') + '"><a class="page-link" href="#" data-pagina="' + destino + '">' + texto + '</a></li>';
        let html = item('&laquo;', pagina - 1, false, pagina <= 1);
        const inicio = Math.max(1, pagina - 2);
        const fin = Math.min(paginas, pagina + 2);
        if (inicio > 1) html += item('1', 1, false, false) + (inicio > 2 ? item('…', pagina, false, true) : '');
        for (let p = inicio; p <= fin; p++) html += item(p, p, p === pagina, false);
        if (fin < paginas) html += (fin < paginas - 1 ? item('…', pagina, false, true) : '') + item(paginas, paginas, false, false);
        html += item('&raquo;', pagina + 1, false, pagina >= paginas);
        $lista.html(html).off('click').on('click', 'a.page-link', function (e) {
            e.preventDefault();
            if ($(this).parent().hasClass('disabled') || $(this).parent().hasClass('active')) return;
            alCambiar(Number($(this).data('pagina')));
        });
    };

    th.confirmar = async function (titulo, texto, textoBoton, icono) {
        const r = await Swal.fire({
            title: titulo, html: texto || '', icon: icono || 'question', showCancelButton: true, reverseButtons: true,
            confirmButtonText: textoBoton || 'Confirmar', cancelButtonText: 'Cancelar', focusCancel: true
        });
        return r.isConfirmed;
    };

    th.pedirTexto = async function (opciones) {
        const o = Object.assign({ titulo: '', etiqueta: '', requerido: true, max: 200, textoBoton: 'Aceptar', placeholder: '' }, opciones);
        const r = await Swal.fire({
            title: o.titulo, input: 'textarea', inputLabel: o.etiqueta, inputPlaceholder: o.placeholder,
            inputAttributes: { maxlength: o.max }, showCancelButton: true, reverseButtons: true,
            confirmButtonText: o.textoBoton, cancelButtonText: 'Cancelar',
            inputValidator: (v) => (o.requerido && !String(v || '').trim() ? 'Este campo es obligatorio.' : undefined)
        });
        return r.isConfirmed ? String(r.value || '').trim() : null;
    };

    th.mostrarClave = (titulo, clave) =>
        Swal.fire({
            title: titulo, icon: 'success', confirmButtonText: 'Entendido',
            html: 'Entrega esta contraseña temporal al usuario. Solo se muestra una vez:<div class="fs-4 fw-bold font-monospace my-2 user-select-all">' + th.esc(clave) + '</div>'
        });

    th.select2 = function ($elementos, opciones) {
        $elementos.each(function () {
            const $el = $(this);
            if ($el.hasClass('select2-hidden-accessible')) return;
            const $modal = $el.closest('.modal');
            $el.select2(Object.assign({
                theme: 'bootstrap-5', width: '100%', language: 'es',
                placeholder: $el.data('placeholder') || '', allowClear: !!$el.data('placeholder') && !$el.prop('multiple'),
                dropdownParent: $modal.length ? $modal : $(document.body)
            }, opciones || {}));
        });
    };

    th.fechaPicker = function (selector, opciones) {
        if (!window.flatpickr) return null;
        return flatpickr(selector, Object.assign({ dateFormat: 'Y-m-d', altInput: true, altFormat: 'd/m/Y', allowInput: false, locale: 'es' }, opciones || {}));
    };

    th.validar = function ($form) {
        let valido = true;
        $form.find('[required]').each(function () {
            const vacio = !String($(this).val() || '').trim();
            $(this).toggleClass('is-invalid', vacio);
            if (vacio) valido = false;
        });
        if (!valido) th.error('Completa los campos obligatorios.');
        return valido;
    };

    th.consultaDebounce = function (funcion, espera) {
        let temporizador = null;
        return function () {
            const args = arguments, contexto = this;
            clearTimeout(temporizador);
            temporizador = setTimeout(() => funcion.apply(contexto, args), espera || 400);
        };
    };

    const campana = {
        contador: async function () {
            if (!$('#campanaContador').length) return;
            try {
                const r = await $.ajax({ url: '/Notificacion/Contador', dataType: 'json', suprimirErrores: true });
                const n = r.sinLeer || 0;
                $('#campanaContador').text(n > 99 ? '99+' : n).toggleClass('d-none', n === 0);
            } catch (e) { }
        },
        listar: async function () {
            const $lista = $('#campanaLista');
            th.cargando($lista);
            try {
                const r = await th.get('/Notificacion/Listar', { pagina: 1, tam: 6 });
                if (!r.items.length) { th.vacio($lista, 'No tienes notificaciones.', 'bi-bell-slash'); return; }
                $lista.html(r.items.map((n) =>
                    '<a href="' + th.esc(n.url || '#') + '" class="list-group-item list-group-item-action' + (n.leida ? '' : ' fw-semibold bg-body-tertiary') + '" data-notif="' + n.idNotificacion + '">' +
                    '<div class="small">' + th.esc(n.titulo) + '</div><div class="small text-muted fw-normal">' + th.esc(n.mensaje) + '</div>' +
                    '<div class="small text-muted fw-normal">' + th.fechaHora(n.fecha) + '</div></a>').join(''));
            } catch (e) { th.vacio($lista, 'No se pudieron cargar las notificaciones.', 'bi-exclamation-circle'); }
        }
    };
    th.campana = campana;

    $(document).on('show.bs.dropdown', '#campanaBoton', () => campana.listar());
    $(document).on('click', '#campanaMenu .dropdown-menu, #campanaMenu', (e) => e.stopPropagation());
    $(document).on('click', '#campanaLeerTodas', async function () {
        await th.post('/Notificacion/Leer', {});
        campana.contador();
        campana.listar();
    });
    $(document).on('click', 'a[data-notif]', function (e) {
        const url = $(this).attr('href');
        const id = $(this).data('notif');
        e.preventDefault();
        $.ajax({ url: '/Notificacion/Leer?id=' + id, type: 'POST', dataType: 'json', suprimirErrores: true }).always(function () {
            window.location.href = url && url !== '#' ? url : '/Notificacion/Index';
        });
    });

    th.carrito = {
        refrescar: async function () {
            if (!$('#carritoContador').length) return;
            try {
                const r = await $.ajax({ url: '/Carrito/Resumen', dataType: 'json', suprimirErrores: true });
                $('#carritoContador').text(r.cantidad).toggleClass('d-none', !r.cantidad);
                $('#carritoMiniTotal').text(th.moneda(r.total));
                const $lista = $('#carritoMiniLista');
                if (!r.items || !r.items.length) { th.vacio($lista, 'Tu carrito está vacío.', 'bi-cart'); return; }
                $lista.html(r.items.map((i) =>
                    '<div class="th-carrito-item d-flex justify-content-between align-items-start gap-2' + (i.activo ? '' : ' text-decoration-line-through text-muted') + '">' +
                    '<div><div class="fw-semibold">' + th.esc(i.nombre) + '</div><small class="text-muted">' + (i.tipo === 'S' ? 'Servicio' : 'Material') + ' × ' + i.cantidad + '</small></div>' +
                    '<div class="text-end"><div>' + th.moneda(i.subtotal) + '</div>' +
                    '<button type="button" class="btn btn-link btn-sm text-danger p-0 js-mini-quitar" data-tipo="' + i.tipo + '" data-id="' + i.id + '">Quitar</button></div></div>').join(''));
            } catch (e) { }
        },
        agregar: async function (tipo, id, cantidad) {
            const r = await th.post('/Carrito/Agregar', { tipo: tipo, id: id, cantidad: cantidad || 1 });
            if (r.ok) { th.ok(r.mensaje); th.carrito.refrescar(); } else th.error(r.mensaje);
            return r;
        }
    };
    $(document).on('click', '.js-mini-quitar', async function () {
        await th.post('/Carrito/Quitar', { tipo: $(this).data('tipo'), id: $(this).data('id') });
        th.carrito.refrescar();
        $(document).trigger('carrito:cambio');
    });
    $(document).on('show.bs.offcanvas', '#carritoMini', () => th.carrito.refrescar());

    $(function () {
        $('[data-bs-toggle="tooltip"]').each(function () { new bootstrap.Tooltip(this); });
        if ($('body').data('rol')) {
            campana.contador();
            setInterval(campana.contador, 30000);
        }
        if ($('body').data('rol') === 'CLIENTE') th.carrito.refrescar();
    });
})(jQuery);
