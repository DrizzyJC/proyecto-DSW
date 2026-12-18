(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/TecnicoAdmin/Listar', formulario: '/TecnicoAdmin/Formulario', guardar: '/TecnicoAdmin/Guardar',
        vacio: 'No hay técnicos con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), estadoVerificacion: $('#fVerificacion').val() || null, estado: $('#fEstado').val() || null }),
        id: (f) => f.idTecnico,
        columnas: [
            { render: (f) => '<strong>' + th.esc(f.nombreCompleto) + '</strong><div class="small text-muted">' + th.esc(f.correo) + ' · ' + th.esc(f.telefono) + '</div>' },
            { render: (f) => '<div class="small">' + th.esc(f.especialidades || 'Sin especialidades') + '</div><div class="small text-muted">' + th.esc(f.distritos || 'Sin distritos') + '</div>' },
            { render: (f) => th.estado(f.estadoVerificacion) },
            { render: (f) => th.estrellas(f.puntajePromedio) + ' <small class="text-muted">(' + f.totalCalificaciones + ')</small>' },
            { render: (f) => th.estado(f.estado) }
        ],
        acciones: (f) => '<a class="btn btn-outline-secondary btn-sm" href="/Verificacion/Index?id=' + f.idTecnico + '" title="Ver verificación"><i class="bi bi-patch-check"></i></a>',
        estado: {
            visible: (f) => f.estado !== 'SUSPENDIDO', url: '/TecnicoAdmin/CambiarEstado', activo: (f) => f.estado === 'ACTIVO' || f.estado === 'PENDIENTE',
            datos: (f, nuevo) => ({ id: f.idTecnico, activo: nuevo }),
            texto: (f, activo) => (activo ? 'No se puede desactivar a un técnico con reservas en curso.' : 'El técnico volverá a su estado según su verificación.')
        }
    });
})(jQuery);
