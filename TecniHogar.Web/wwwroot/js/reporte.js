(function ($) {
    'use strict';

    const rutas = { 'reservas': 'Reservas', 'ingresos': 'Ingresos', 'servicios-top': 'ServiciosTop', 'ranking': 'Ranking', 'reclamos': 'Reclamos', 'stock-bajo': 'StockBajo' };
    const filtros = {
        'reservas': ['desde', 'hasta', 'idEstado', 'idEspecialidad', 'idDistrito', 'idTecnico'],
        'ingresos': ['desde', 'hasta', 'idTecnico', 'idEspecialidad'],
        'servicios-top': ['desde', 'hasta', 'idEspecialidad'],
        'ranking': ['idEspecialidad'],
        'reclamos': ['desde', 'hasta', 'estado', 'tipo'],
        'stock-bajo': ['idEspecialidad']
    };
    const estado = { reporte: null, pagina: 1 };

    function parametros() {
        const p = {};
        (filtros[estado.reporte] || []).forEach((nombre) => {
            const valor = $('#filtrosReporte [name="' + nombre + '"]').val();
            if (valor) p[nombre] = valor;
        });
        return p;
    }

    function celda(columna, valor) {
        if (valor === null || valor === undefined || valor === '') return '';
        switch (columna.tipo) {
            case 'moneda': return th.moneda(valor);
            case 'fecha': return th.fecha(valor);
            case 'fechahora': return th.fechaHora(valor);
            case 'hora': return th.hora(valor);
            case 'decimal': return Number(valor).toFixed(2);
            case 'entero': return String(valor);
            default: return th.esc(String(valor).replace(/_/g, ' '));
        }
    }

    function mostrarFiltros() {
        const activos = filtros[estado.reporte] || [];
        $('#filtrosReporte [data-filtro]').each(function () { $(this).toggleClass('d-none', activos.indexOf($(this).data('filtro')) === -1); });
    }

    async function consultar() {
        const tam = Number($('#tam').val());
        const $cuerpo = $('#cuerpoReporte');
        $cuerpo.html('<tr><td><div class="th-cargando">Consultando...</div></td></tr>');
        const r = await $.ajax({
            url: '/Reporte/' + rutas[estado.reporte], data: Object.assign(parametros(), { pagina: estado.pagina, tam: tam }), dataType: 'json',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }, suprimirErrores: true
        }).catch((xhr) => xhr.responseJSON || { ok: false, mensaje: 'No se pudo consultar el reporte.' });
        if (r.ok === false) { th.error(r.mensaje); $cuerpo.empty(); return; }
        $('#cabeceraReporte').html(r.columnas.map((c) => '<th class="' + (['moneda', 'entero', 'decimal'].indexOf(c.tipo) >= 0 ? 'text-end' : '') + '">' + th.esc(c.titulo) + '</th>').join(''));
        if (!r.items.length) {
            $cuerpo.html('<tr><td colspan="' + r.columnas.length + '"><div class="th-vacio"><i class="bi bi-inbox"></i>No hay datos para los filtros seleccionados.</div></td></tr>');
        } else {
            $cuerpo.html(r.items.map((f) => '<tr>' + r.columnas.map((c) => '<td class="' + (['moneda', 'entero', 'decimal'].indexOf(c.tipo) >= 0 ? 'text-end' : '') + '">' + celda(c, f[c.campo]) + '</td>').join('') + '</tr>').join(''));
        }
        $('#pieReporte').html('<strong>' + r.total + '</strong> registros' + (r.montoTotal !== null && r.montoTotal !== undefined ? ' · Monto total: <strong>' + th.moneda(r.montoTotal) + '</strong>' : ''));
        th.paginacion('pag', r.total, estado.pagina, tam, (p) => { estado.pagina = p; consultar(); });
    }

    function exportar(accion) {
        const consulta = $.param(Object.assign({ reporte: estado.reporte }, parametros()));
        window.location.href = '/Reporte/' + accion + '?' + consulta;
    }

    $(function () {
        th.select2($('.js-select2'));
        th.fechaPicker('#desde');
        th.fechaPicker('#hasta');
        estado.reporte = $('#pestanasReporte button.active').data('reporte');
        mostrarFiltros();

        $('#pestanasReporte').on('click', 'button', function () {
            $('#pestanasReporte button').removeClass('active');
            $(this).addClass('active');
            estado.reporte = $(this).data('reporte');
            estado.pagina = 1;
            mostrarFiltros();
            consultar();
        });
        $('#filtrosReporte').on('submit', function (e) { e.preventDefault(); estado.pagina = 1; consultar(); });
        $('#tam').on('change', function () { estado.pagina = 1; consultar(); });
        $('#btnExcel').on('click', () => exportar('ExportarExcel'));
        $('#btnPdf').on('click', () => exportar('ExportarPdf'));
        consultar();
    });
})(jQuery);
