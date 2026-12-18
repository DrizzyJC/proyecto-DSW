(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/Servicio/Listar', formulario: '/Servicio/Formulario', guardar: '/Servicio/Guardar',
        vacio: 'No hay servicios con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), idEspecialidad: $('#fEspecialidad').val() || null, estado: $('#fEstado').val() || null }),
        id: (f) => f.idServicio,
        columnas: [
            { render: (f) => '<strong>' + th.esc(f.nombre) + '</strong><div class="small text-muted">' + th.esc(f.descripcion) + '</div>' },
            { render: (f) => th.esc(f.especialidad) },
            { clase: 'text-end', render: (f) => th.moneda(f.precioBase) },
            { render: (f) => th.duracion(f.duracionMinutos) },
            { render: (f) => th.estado(f.estado ? 'ACTIVO' : 'INACTIVO') }
        ],
        estado: {
            url: '/Servicio/CambiarEstado', activo: (f) => f.estado, datos: (f, nuevo) => ({ id: f.idServicio, estado: nuevo }),
            texto: (f, activo) => (activo ? 'El servicio dejará de mostrarse en el catálogo.' : 'El servicio volverá a mostrarse en el catálogo.')
        }
    });
})(jQuery);
