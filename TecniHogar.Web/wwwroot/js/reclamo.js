(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };

    async function cargarMis() {
        const $t = $('#tablaReclamos');
        $t.html('<tr><td colspan="6"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/Reclamo/Mis', { pagina: estado.pagina, tam: estado.tam });
        if (!r.items.length) { $t.html('<tr><td colspan="6"><div class="th-vacio"><i class="bi bi-chat-left"></i>Aún no registraste reclamos ni quejas.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $t.html(r.items.map((c) =>
            '<tr><td>' + c.idReclamo + '</td><td>' + th.fechaHora(c.fechaRegistro) + '</td><td>' + th.esc(c.tipo) + '</td>' +
            '<td><a href="/Reserva/Detalle/' + c.idReserva + '">' + th.esc(c.numeroReserva) + '</a></td><td>' + th.estado(c.estado) + '</td>' +
            '<td><div class="small">' + th.esc(c.detalle) + '</div>' +
            (c.respuesta ? '<div class="alert alert-light border py-1 px-2 small mt-1 mb-0"><strong>Respuesta:</strong> ' + th.esc(c.respuesta) + '</div>' : '') + '</td></tr>').join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargarMis(); }

    function iniciarFormulario() {
        const $raiz = $('#formReclamo');
        const sincronizar = () => $('#btnEnviar').prop('disabled', !$('#aceptaDatos').is(':checked'));
        $('#aceptaDatos').on('change', sincronizar);
        $('#detalle').on('input', function () { $('#contadorDetalle').text($(this).val().length); });
        $('#pedido').on('input', function () { $('#contadorPedido').text($(this).val().length); });
        sincronizar();
        $('#btnEnviar').on('click', async function () {
            const detalle = String($('#detalle').val() || '').trim();
            const pedido = String($('#pedido').val() || '').trim();
            if (!detalle || !pedido) { th.error('Completa lo ocurrido y lo que solicitas.'); return; }
            const $boton = $(this).prop('disabled', true);
            try {
                const r = await th.post('/Reclamo/Registrar', {
                    idReserva: Number($raiz.data('id')), tipo: $('input[name=tipo]:checked').val(), detalle: detalle, pedidoConsumidor: pedido, aceptaDatos: $('#aceptaDatos').is(':checked')
                });
                if (r.ok) {
                    await Swal.fire({ icon: 'success', title: 'Registro enviado', text: r.mensaje, confirmButtonText: 'Ver mis reclamos' });
                    window.location.href = '/Reclamo/Mis';
                } else th.error(r.mensaje);
            } finally { $boton.prop('disabled', false); }
        });
    }

    $(function () {
        if ($('#formReclamo').length) iniciarFormulario();
        if ($('#tablaReclamos').length) cargarMis();
    });
})(jQuery);
