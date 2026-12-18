(function ($) {
    'use strict';

    let pagina = 1;
    const tam = 10;

    async function cargar() {
        const $lista = $('#listaNotificaciones');
        th.cargando($lista);
        const r = await th.get('/Notificacion/Listar', { pagina: pagina, tam: tam, soloNoLeidas: $('#soloNoLeidas').is(':checked') });
        if (!r.items.length) { th.vacio($lista, 'No tienes notificaciones.', 'bi-bell-slash'); th.paginacion('pag', 0, 1, tam, cargarPagina); return; }
        $lista.html(r.items.map((n) =>
            '<a href="' + th.esc(n.url || '#') + '" class="list-group-item list-group-item-action py-3' + (n.leida ? '' : ' bg-body-tertiary') + '" data-notif="' + n.idNotificacion + '">' +
            '<div class="d-flex justify-content-between"><span class="fw-semibold">' + (n.leida ? '' : '<i class="bi bi-circle-fill text-primary small me-1"></i>') + th.esc(n.titulo) + '</span>' +
            '<small class="text-muted">' + th.fechaHora(n.fecha) + '</small></div>' +
            '<div class="text-muted">' + th.esc(n.mensaje) + '</div></a>').join(''));
        th.paginacion('pag', r.total, pagina, tam, cargarPagina);
    }

    function cargarPagina(p) { pagina = p; cargar(); }

    $(function () {
        cargar();
        $('#soloNoLeidas').on('change', () => cargarPagina(1));
        $('#btnLeerTodas').on('click', async function () {
            await th.post('/Notificacion/Leer', {});
            th.campana.contador();
            cargar();
        });
    });
})(jQuery);
