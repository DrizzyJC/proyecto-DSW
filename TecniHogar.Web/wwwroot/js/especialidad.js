(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/Especialidad/Listar', formulario: '/Especialidad/Formulario', guardar: '/Especialidad/Guardar',
        vacio: 'No hay especialidades con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), estado: $('#fEstado').val() || null }),
        id: (f) => f.idEspecialidad,
        columnas: [
            { render: (f) => '<i class="bi ' + th.esc(f.icono || 'bi-tools') + ' me-1"></i><strong>' + th.esc(f.nombre) + '</strong><div class="small text-muted">' + th.esc(f.descripcion) + '</div>' },
            { render: (f) => f.serviciosActivos },
            { render: (f) => th.estado(f.estado ? 'ACTIVO' : 'INACTIVO') }
        ],
        estado: {
            url: '/Especialidad/CambiarEstado', activo: (f) => f.estado, datos: (f, nuevo) => ({ id: f.idEspecialidad, estado: nuevo }),
            texto: (f, activo) => (activo ? 'No se puede desactivar una especialidad con servicios activos.' : 'La especialidad volverá a estar disponible.')
        }
    });
})(jQuery);
