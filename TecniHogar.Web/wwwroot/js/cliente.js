(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/Cliente/Listar', formulario: '/Cliente/Formulario', guardar: '/Cliente/Guardar',
        vacio: 'No hay clientes con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), estado: $('#fEstado').val() || null }),
        id: (f) => f.idCliente,
        columnas: [
            { render: (f) => '<strong>' + th.esc(f.nombreCompleto) + '</strong><div class="small text-muted">' + th.esc(f.tipoDocumento) + ' ' + th.esc(f.numeroDocumento) + '</div>' },
            { render: (f) => th.esc(f.correo) + '<div class="small text-muted"><i class="bi bi-telephone"></i> ' + th.esc(f.telefono) + '</div>' },
            { render: (f) => th.esc(f.distrito) + '<div class="small text-muted">' + th.esc(f.direccion) + '</div>' },
            { render: (f) => th.estado(f.estado) }
        ],
        estado: {
            visible: (f) => f.estado !== 'SUSPENDIDO', url: '/Cliente/CambiarEstado', activo: (f) => f.estado === 'ACTIVO',
            datos: (f, nuevo) => ({ id: f.idCliente, activo: nuevo }),
            texto: (f, activo) => (activo ? 'No se puede desactivar a un cliente con reservas en curso.' : 'El cliente podrá volver a iniciar sesión.')
        }
    });
})(jQuery);
