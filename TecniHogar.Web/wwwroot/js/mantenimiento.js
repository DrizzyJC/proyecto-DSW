(function ($) {
    'use strict';

    th.mantenimiento = function (cfg) {
        const estado = { pagina: 1, tam: cfg.tam || 10 };
        const $tbody = $('#tablaMant');
        const columnasTotal = cfg.columnas.length + 1;
        const modal = new bootstrap.Modal(document.getElementById('modalMant'));
        const $contenido = $('#modalMantContenido');
        let filas = [];

        function botones(f) {
            let html = '<button type="button" class="btn btn-outline-primary btn-sm js-m-editar" title="Editar"><i class="bi bi-pencil"></i></button> ';
            if (cfg.estado && (!cfg.estado.visible || cfg.estado.visible(f))) {
                const activo = cfg.estado.activo(f);
                html += '<button type="button" class="btn btn-outline-' + (activo ? 'danger' : 'success') + ' btn-sm js-m-estado" title="' + (activo ? 'Desactivar' : 'Activar') + '"><i class="bi ' + (activo ? 'bi-toggle-on' : 'bi-toggle-off') + '"></i></button> ';
            }
            if (cfg.acciones) html += cfg.acciones(f);
            return html;
        }

        function fila(f, i) {
            const celdas = cfg.columnas.map((c) => '<td class="' + (c.clase || '') + '">' + c.render(f) + '</td>').join('');
            return '<tr data-i="' + i + '">' + celdas + '<td class="text-end text-nowrap">' + botones(f) + '</td></tr>';
        }

        async function cargar() {
            $tbody.html('<tr><td colspan="' + columnasTotal + '"><div class="th-cargando">Cargando...</div></td></tr>');
            const r = await th.get(cfg.listar, Object.assign({ pagina: estado.pagina, tam: estado.tam }, cfg.filtros ? cfg.filtros() : {}));
            filas = r.items;
            if (!filas.length) {
                $tbody.html('<tr><td colspan="' + columnasTotal + '"><div class="th-vacio"><i class="bi bi-inbox"></i>' + th.esc(cfg.vacio || 'No hay registros para mostrar.') + '</div></td></tr>');
                th.paginacion('pag', 0, 1, estado.tam, irPagina);
                return;
            }
            $tbody.html(filas.map(fila).join(''));
            th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
        }

        function irPagina(p) { estado.pagina = p; cargar(); }
        function recargar() { estado.pagina = 1; cargar(); }
        const filaActual = (el) => filas[Number($(el).closest('tr').data('i'))];

        async function abrir(id) {
            th.cargando($contenido);
            modal.show();
            try {
                const html = await $.ajax({ url: cfg.formulario, data: { id: id || null }, dataType: 'html', headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                $contenido.html(html);
                th.select2($contenido.find('.js-select2'));
                if (cfg.alAbrir) cfg.alAbrir($contenido);
            } catch (e) { modal.hide(); }
        }

        $contenido.on('submit', 'form', async function (e) {
            e.preventDefault();
            const $form = $(this);
            if (!th.validar($form)) return;
            const $boton = $form.find('[type=submit]').prop('disabled', true);
            try {
                const r = await th.postForm(cfg.guardar, $form.serialize());
                if (th.resultado(r)) {
                    modal.hide();
                    if (r.claveTemporal) await th.mostrarClave('Cuenta creada', r.claveTemporal);
                    cargar();
                }
            } finally { $boton.prop('disabled', false); }
        });

        $tbody.on('click', '.js-m-editar', function () { abrir(cfg.id(filaActual(this))); });

        $tbody.on('click', '.js-m-estado', async function () {
            const f = filaActual(this);
            const activo = cfg.estado.activo(f);
            const texto = cfg.estado.texto ? cfg.estado.texto(f, activo) : '';
            if (!(await th.confirmar(activo ? '¿Desactivar el registro?' : '¿Activar el registro?', texto, activo ? 'Desactivar' : 'Activar', 'warning'))) return;
            const r = await th.postForm(cfg.estado.url, cfg.estado.datos(f, !activo));
            if (th.resultado(r)) cargar();
        });

        $tbody.on('click', '[data-accion]', async function () {
            if (!cfg.alAccion) return;
            const recargarLista = await cfg.alAccion($(this).attr('data-accion'), filaActual(this));
            if (recargarLista) cargar();
        });

        $(function () {
            $('#btnNuevo').on('click', () => abrir(null));
            $('#filtrosMant').on('change', 'select, input[type=checkbox]', recargar);
            $('#filtrosMant').on('input', 'input[type=search], input[type=text]', th.consultaDebounce(recargar, 400));
            $('#filtrosMant').on('submit', (e) => e.preventDefault());
            th.select2($('#filtrosMant .js-select2'));
            cargar();
        });

        return { cargar: cargar, recargar: recargar };
    };
})(jQuery);
