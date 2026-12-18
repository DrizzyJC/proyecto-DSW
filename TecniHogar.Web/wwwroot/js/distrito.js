(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/Distrito/Listar', formulario: '/Distrito/Formulario', guardar: '/Distrito/Guardar',
        vacio: 'No hay distritos con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), idProvincia: $('#fProvincia').val() || null, esCobertura: $('#fCobertura').val() || null, estado: $('#fEstado').val() || null }),
        id: (f) => f.idDistrito,
        columnas: [
            { render: (f) => '<code>' + th.esc(f.idDistrito) + '</code>' },
            { render: (f) => '<strong>' + th.esc(f.nombre) + '</strong><div class="small text-muted">' + th.esc(f.provincia) + ' · ' + th.esc(f.departamento) + '</div>' },
            { clase: 'text-end', render: (f) => th.moneda(f.cargoDesplazamiento) },
            { render: (f) => '<small>' + Number(f.latitud).toFixed(4) + ', ' + Number(f.longitud).toFixed(4) + '</small>' },
            { render: (f) => (f.esCobertura ? '<span class="badge th-estado th-estado-ACTIVO">Con cobertura</span>' : '<span class="badge th-estado th-estado-INACTIVO">Sin cobertura</span>') },
            { render: (f) => th.estado(f.estado ? 'ACTIVO' : 'INACTIVO') }
        ],
        acciones: (f) => f.estado ? '<button type="button" class="btn btn-outline-secondary btn-sm" data-accion="cobertura" title="' + (f.esCobertura ? 'Quitar cobertura' : 'Habilitar cobertura') + '"><i class="bi ' + (f.esCobertura ? 'bi-geo-alt-fill' : 'bi-geo-alt') + '"></i></button>' : '',
        alAccion: async function (accion, f) {
            if (accion !== 'cobertura') return false;
            const nuevo = !f.esCobertura;
            if (!(await th.confirmar(nuevo ? '¿Habilitar cobertura?' : '¿Quitar la cobertura?', nuevo ? 'Los clientes podrán reservar servicios en este distrito.' : 'No se podrá reservar en este distrito. Se validan las reservas pendientes.', nuevo ? 'Habilitar' : 'Quitar', 'warning'))) return false;
            return th.resultado(await th.postForm('/Distrito/CambiarCobertura', { id: f.idDistrito, esCobertura: nuevo }));
        },
        estado: {
            url: '/Distrito/CambiarCobertura', activo: (f) => f.estado, datos: (f, nuevo) => ({ id: f.idDistrito, estado: nuevo }),
            texto: (f, activo) => (activo ? 'El distrito se desactivará y perderá su cobertura.' : 'El distrito volverá a estar activo (la cobertura se habilita por separado).')
        }
    });
})(jQuery);
