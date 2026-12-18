(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 10 };
    const obligatorios = [['DNI', 'DNI'], ['ANTECEDENTES', 'Certificado de antecedentes'], ['CERTIFICADO', 'Certificado o constancia']];
    let modal = null;
    let tecnicoActual = null;

    async function cargar() {
        const $t = $('#tablaVerificacion');
        $t.html('<tr><td colspan="5"><div class="th-cargando">Cargando...</div></td></tr>');
        const r = await th.get('/Verificacion/Pendientes', { estadoVerificacion: $('#fVerificacion').val(), buscar: $('#fBuscar').val() || null, pagina: estado.pagina, tam: estado.tam });
        if (!r.items.length) { $t.html('<tr><td colspan="5"><div class="th-vacio"><i class="bi bi-patch-check"></i>No hay técnicos en este estado.</div></td></tr>'); th.paginacion('pag', 0, 1, estado.tam, irPagina); return; }
        $t.html(r.items.map((t) =>
            '<tr><td><strong>' + th.esc(t.nombreCompleto) + '</strong><div class="small text-muted">' + th.esc(t.correo) + '</div></td>' +
            '<td>' + th.esc(t.numeroDocumento) + '</td><td>' + t.aniosExperiencia + ' años</td><td>' + th.estado(t.estadoVerificacion) + '</td>' +
            '<td class="text-end"><button type="button" class="btn btn-primary btn-sm js-revisar" data-id="' + t.idTecnico + '"><i class="bi bi-search"></i> Revisar</button></td></tr>').join(''));
        th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
    }

    function irPagina(p) { estado.pagina = p; cargar(); }
    function recargar() { estado.pagina = 1; cargar(); }

    function fila(doc) {
        const estadoDoc = th.estado(doc.estado);
        const botones = doc.estado === 'PENDIENTE'
            ? '<button type="button" class="btn btn-success btn-sm js-aprobar" data-id="' + doc.idDocumento + '"><i class="bi bi-check-lg"></i> Aprobar</button> ' +
              '<button type="button" class="btn btn-outline-danger btn-sm js-rechazar" data-id="' + doc.idDocumento + '"><i class="bi bi-x-lg"></i> Rechazar</button>'
            : '';
        return '<div class="d-flex flex-wrap justify-content-between align-items-center border rounded p-2 mb-2"><div><div class="small text-muted">' + th.esc(doc.tipoDocumento) + '</div>' +
            '<div><i class="bi bi-paperclip"></i> ' + th.esc(doc.nombreOriginal) + ' <small class="text-muted">· ' + th.fechaHora(doc.fechaSubida) + '</small></div>' +
            (doc.observacion ? '<div class="small text-danger">' + th.esc(doc.observacion) + '</div>' : '') + '</div>' +
            '<div class="d-flex align-items-center gap-2">' + estadoDoc + '<a class="btn btn-outline-primary btn-sm" target="_blank" rel="noopener" href="/Documento/Ver/' + doc.idDocumento + '"><i class="bi bi-eye"></i> Ver</a>' + botones + '</div></div>';
    }

    async function pintarRevision() {
        const t = tecnicoActual;
        const docs = await th.get('/Verificacion/Documentos', { idTecnico: t.idTecnico });
        const vigentes = docs.filter((d) => d.esVigente);
        const aprobados = obligatorios.filter(([tipo]) => vigentes.some((d) => d.tipoDocumento === tipo && d.estado === 'APROBADO')).length;
        const faltantes = obligatorios.filter(([tipo]) => !vigentes.some((d) => d.tipoDocumento === tipo)).map(([, nombre]) => nombre);
        const cerrado = t.estadoVerificacion === 'VERIFICADO' || t.estadoVerificacion === 'RECHAZADO';
        $('#contenidoRevision').html(
            '<div class="modal-header"><h5 class="modal-title">Verificación de ' + th.esc(t.nombres + ' ' + t.apellidos) + ' ' + th.estado(t.estadoVerificacion) + '</h5><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button></div>' +
            '<div class="modal-body"><div class="row g-3"><div class="col-lg-4"><div class="small text-muted">Documento</div><div>' + th.esc(t.tipoDocumento) + ' ' + th.esc(t.numeroDocumento) + '</div>' +
            '<div class="small text-muted mt-2">Contacto</div><div>' + th.esc(t.correo) + '<br>' + th.esc(t.telefono) + '</div>' +
            '<div class="small text-muted mt-2">Experiencia</div><div>' + t.aniosExperiencia + ' años</div>' +
            '<div class="small text-muted mt-2">Presentación</div><div class="small">' + th.esc(t.descripcion) + '</div></div>' +
            '<div class="col-lg-8"><h6>Documentos (' + aprobados + ' de 3 obligatorios aprobados)</h6>' +
            (vigentes.length ? vigentes.map(fila).join('') : '<div class="th-vacio"><i class="bi bi-folder2-open"></i>Aún no subió documentos.</div>') +
            (faltantes.length ? '<div class="alert alert-warning py-2 small">Falta cargar: ' + th.esc(faltantes.join(', ')) + '.</div>' : '') + '</div></div></div>' +
            '<div class="modal-footer justify-content-between"><div>' +
            (cerrado ? '' : '<button type="button" class="btn btn-outline-danger js-decidir" data-resultado="RECHAZADO">Rechazar técnico</button> <button type="button" class="btn btn-outline-warning js-decidir" data-resultado="OBSERVADO">Observar</button>') +
            '</div><div>' + (cerrado ? '' : '<button type="button" class="btn btn-success js-decidir" data-resultado="VERIFICADO"' + (aprobados < 3 ? ' disabled' : '') + '><i class="bi bi-patch-check"></i> Verificar técnico</button> ') +
            '<button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cerrar</button></div></div>');
    }

    async function abrir(id) {
        tecnicoActual = await th.get('/Verificacion/Tecnico/' + id);
        await pintarRevision();
        modal.show();
    }

    $(function () {
        modal = new bootstrap.Modal(document.getElementById('modalRevision'));
        $('#fVerificacion').on('change', recargar);
        $('#fBuscar').on('input', th.consultaDebounce(recargar, 400));
        $('#filtrosVerificacion').on('submit', (e) => e.preventDefault());
        $('#tablaVerificacion').on('click', '.js-revisar', function () { abrir($(this).data('id')); });

        $('#contenidoRevision').on('click', '.js-aprobar', async function () {
            const r = await th.post('/Verificacion/RevisarDocumento', { id: Number($(this).data('id')), aprobado: true });
            if (th.resultado(r)) pintarRevision();
        });
        $('#contenidoRevision').on('click', '.js-rechazar', async function () {
            const id = Number($(this).data('id'));
            const motivo = await th.pedirTexto({ titulo: 'Rechazar documento', etiqueta: 'Indica el motivo (lo verá el técnico)', textoBoton: 'Rechazar', max: 250 });
            if (!motivo) return;
            const r = await th.post('/Verificacion/RevisarDocumento', { id: id, aprobado: false, observacion: motivo });
            if (th.resultado(r)) { tecnicoActual = await th.get('/Verificacion/Tecnico/' + tecnicoActual.idTecnico); pintarRevision(); }
        });
        $('#contenidoRevision').on('click', '.js-decidir', async function () {
            const resultado = $(this).data('resultado');
            let observacion = null;
            if (resultado !== 'VERIFICADO') {
                observacion = await th.pedirTexto({ titulo: resultado === 'OBSERVADO' ? 'Observar al técnico' : 'Rechazar al técnico', etiqueta: 'Escribe la observación o el motivo (lo verá el técnico)', textoBoton: 'Confirmar', max: 250 });
                if (!observacion) return;
            } else if (!(await th.confirmar('¿Verificar al técnico?', 'Podrá recibir solicitudes de los clientes.', 'Verificar', 'question'))) return;
            const r = await th.post('/Verificacion/Resolver', { idTecnico: tecnicoActual.idTecnico, resultado: resultado, observacion: observacion });
            if (th.resultado(r)) { modal.hide(); cargar(); }
        });

        cargar();
        const abrirId = Number($('#verificacion').data('abrir'));
        if (abrirId) { $('#fVerificacion').append('<option value="">Todos</option>'); abrir(abrirId); }
    });
})(jQuery);
