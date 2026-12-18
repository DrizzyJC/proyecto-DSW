(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };
    let modal = null;
    let actual = null;

    async function cargar() {
        const $t = $('#tablaReclamos');
        $t.html('<tr><td colspan="8"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/ReclamoAdmin/Listar', { estado: $('#fEstado').val() || null, tipo: $('#fTipo').val() || null, buscar: $('#fBuscar').val() || null, pagina: estado.pagina, tam: estado.tam });
        if (!r.items.length) { $t.html('<tr><td colspan="8"><div class="th-vacio"><i class="bi bi-chat-left"></i>No hay registros con esos filtros.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $t.html(r.items.map((c) =>
            '<tr><td>' + c.idReclamo + '</td><td>' + th.fechaHora(c.fechaRegistro) + '</td><td>' + th.esc(c.tipo) + '</td><td>' + th.esc(c.numeroReserva) + '</td><td>' + th.esc(c.cliente) + '</td><td>' + th.esc(c.tecnico) + '</td>' +
            '<td>' + th.estado(c.estado) + '</td><td class="text-end"><button type="button" class="btn btn-primary btn-sm js-atender" data-id="' + c.idReclamo + '">' + (c.estado === 'RESUELTO' || c.estado === 'RECHAZADO' ? 'Ver' : 'Atender') + '</button></td></tr>').join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); }
    function recargar() { estado.pagina = 1; cargar(); }

    async function abrir(id) {
        actual = await th.get('/ReclamoAdmin/Detalle/' + id);
        const cerrado = actual.estado === 'RESUELTO' || actual.estado === 'RECHAZADO';
        $('#contenidoReclamo').html(
            '<div class="modal-header"><h5 class="modal-title">' + th.esc(actual.tipo) + ' N.° ' + actual.idReclamo + ' ' + th.estado(actual.estado) + '</h5><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div>' +
            '<div class="modal-body"><div class="row g-3"><div class="col-md-6"><div class="small text-muted">Cliente</div><div>' + th.esc(actual.cliente) + '</div><div class="small">' + th.esc(actual.correoCliente) + ' · ' + th.esc(actual.telefonoCliente) + '</div></div>' +
            '<div class="col-md-6"><div class="small text-muted">Técnico</div><div>' + th.esc(actual.tecnico) + '</div><div class="small">Puntaje ' + Number(actual.puntajePromedio || 0).toFixed(1) + ' (' + (actual.totalCalificaciones || 0) + ') · ' + (actual.reclamosDelTecnico || 0) + ' reclamos en total</div></div>' +
            '<div class="col-12"><div class="small text-muted">Reserva</div><div><a href="/Reserva/Detalle/' + actual.idReserva + '" target="_blank" rel="noopener">' + th.esc(actual.numeroReserva) + '</a> · ' + th.fecha(actual.fechaReserva) + ' · ' + th.esc(String(actual.estadoReserva).replace(/_/g, ' ')) + ' · ' + th.moneda(actual.totalEstimado) + '</div></div>' +
            '<div class="col-12"><div class="small text-muted">Detalle del cliente</div><div class="border rounded p-2">' + th.esc(actual.detalle) + '</div></div>' +
            '<div class="col-12"><div class="small text-muted">Pedido del cliente</div><div class="border rounded p-2">' + th.esc(actual.pedidoConsumidor) + '</div></div>' +
            (cerrado ? '<div class="col-12"><div class="small text-muted">Respuesta (' + th.fechaHora(actual.fechaRespuesta) + ')</div><div class="alert alert-light border mb-0">' + th.esc(actual.respuesta) + '</div></div>' :
                '<div class="col-md-4"><label class="form-label" for="nuevoEstado">Nuevo estado</label><select class="form-select" id="nuevoEstado"><option value="EN_REVISION">En revisión</option><option value="RESUELTO">Resuelto</option><option value="RECHAZADO">Rechazado</option></select></div>' +
                '<div class="col-12"><label class="form-label" for="respuesta">Respuesta al cliente</label><textarea class="form-control" id="respuesta" rows="4" maxlength="1000">' + th.esc(actual.respuesta || '') + '</textarea><div class="form-text">Obligatoria al resolver o rechazar.</div></div>') +
            '</div></div><div class="modal-footer"><button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cerrar</button>' +
            (cerrado ? '' : '<button type="button" class="btn btn-primary" id="btnResponder"><i class="bi bi-send"></i> Guardar atención</button>') + '</div>');
        modal.show();
    }

    $(function () {
        modal = new bootstrap.Modal(document.getElementById('modalReclamo'));
        $('#fEstado, #fTipo').on('change', recargar);
        $('#fBuscar').on('input', th.consultaDebounce(recargar, 400));
        $('#filtrosReclamos').on('submit', (e) => e.preventDefault());
        $('#tablaReclamos').on('click', '.js-atender', function () { abrir($(this).data('id')); });
        $('#contenidoReclamo').on('click', '#btnResponder', async function () {
            const nuevoEstado = $('#nuevoEstado').val();
            const respuesta = String($('#respuesta').val() || '').trim();
            if (nuevoEstado !== 'EN_REVISION' && !respuesta) { th.error('Escribe la respuesta al cliente.'); return; }
            const r = await th.post('/ReclamoAdmin/Responder', { idReclamo: actual.idReclamo, estado: nuevoEstado, respuesta: respuesta || null });
            if (th.resultado(r)) { modal.hide(); cargar(); }
        });
        cargar();
        const abrirId = Number($('#reclamos').data('abrir'));
        if (abrirId) abrir(abrirId);
    });
})(jQuery);
