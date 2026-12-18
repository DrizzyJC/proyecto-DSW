(function ($) {
    'use strict';

    const nombres = { TARJETA: 'Tarjeta', YAPE: 'Yape', PLIN: 'Plin', EFECTIVO: 'Efectivo' };
    const iconos = { TARJETA: 'bi-credit-card', YAPE: 'bi-phone', PLIN: 'bi-phone-vibrate', EFECTIVO: 'bi-cash-coin' };

    th.pago = {
        luhn: function (numero) {
            const d = String(numero).replace(/\D/g, '');
            if (d.length < 13 || d.length > 19) return false;
            let suma = 0;
            let alterno = false;
            for (let i = d.length - 1; i >= 0; i--) {
                let n = parseInt(d.charAt(i), 10);
                if (alterno) { n *= 2; if (n > 9) n -= 9; }
                suma += n;
                alterno = !alterno;
            }
            return suma % 10 === 0;
        },
        vencimientoValido: function (texto) {
            const m = /^(\d{2})\/(\d{2})$/.exec(texto);
            if (!m) return false;
            const mes = parseInt(m[1], 10);
            const anio = 2000 + parseInt(m[2], 10);
            if (mes < 1 || mes > 12) return false;
            const ahora = new Date();
            return anio > ahora.getFullYear() || (anio === ahora.getFullYear() && mes >= ahora.getMonth() + 1);
        },
        html: function (metodos, opciones) {
            const o = Object.assign({ operacion: false }, opciones);
            const id = 'pm' + Math.random().toString(36).slice(2, 7);
            let html = '<div class="js-pago text-start" data-operacion="' + (o.operacion ? '1' : '0') + '"><div class="btn-group w-100 mb-3" role="group">';
            (metodos || ['TARJETA', 'YAPE', 'PLIN']).forEach(function (m, i) {
                html += '<input type="radio" class="btn-check js-metodo" name="' + id + '" id="' + id + m + '" value="' + m + '"' + (i === 0 ? ' checked' : '') + '>' +
                    '<label class="btn btn-outline-primary" for="' + id + m + '"><i class="bi ' + iconos[m] + '"></i> ' + nombres[m] + '</label>';
            });
            html += '</div>' +
                '<div class="js-campos-tarjeta"><div class="mb-2"><input class="form-control js-tarjeta-numero" placeholder="Número de tarjeta" inputmode="numeric" autocomplete="cc-number" maxlength="23"></div>' +
                '<div class="row g-2"><div class="col-6"><input class="form-control js-tarjeta-vence" placeholder="MM/AA" maxlength="5" autocomplete="cc-exp"></div>' +
                '<div class="col-6"><input type="password" class="form-control js-tarjeta-cvv" placeholder="CVV" maxlength="4" inputmode="numeric" autocomplete="cc-csc"></div></div>' +
                '<div class="form-text">Pago simulado: usa una tarjeta válida (ej. 4111 1111 1111 1111). Las que terminan en 0000 se rechazan.</div></div>' +
                '<div class="js-campos-celular d-none"><input class="form-control js-celular" placeholder="Celular asociado (9 dígitos)" inputmode="numeric" maxlength="9">' +
                (o.operacion ? '<input class="form-control mt-2 js-operacion" placeholder="Número de operación" maxlength="30">' : '') + '</div></div>';
            return html;
        },
        activar: function ($c) {
            const alternar = function () {
                const metodo = $c.find('.js-metodo:checked').val();
                $c.find('.js-campos-tarjeta').toggleClass('d-none', metodo !== 'TARJETA');
                $c.find('.js-campos-celular').toggleClass('d-none', metodo !== 'YAPE' && metodo !== 'PLIN');
            };
            $c.on('change', '.js-metodo', alternar);
            $c.on('input', '.js-tarjeta-numero', function () { $(this).val($(this).val().replace(/\D/g, '').substring(0, 19).replace(/(.{4})/g, '$1 ').trim()); });
            $c.on('input', '.js-tarjeta-vence', function () {
                let v = $(this).val().replace(/\D/g, '').substring(0, 4);
                if (v.length > 2) v = v.substring(0, 2) + '/' + v.substring(2);
                $(this).val(v);
            });
            $c.on('input', '.js-tarjeta-cvv, .js-celular', function () { $(this).val($(this).val().replace(/\D/g, '')); });
            alternar();
        },
        leer: function ($c) {
            const metodo = $c.find('.js-metodo:checked').val();
            if (metodo === 'TARJETA') {
                const numero = String($c.find('.js-tarjeta-numero').val() || '').replace(/\D/g, '');
                if (!th.pago.luhn(numero)) return { ok: false, mensaje: 'El número de tarjeta no es válido.' };
                if (!th.pago.vencimientoValido($c.find('.js-tarjeta-vence').val())) return { ok: false, mensaje: 'La fecha de vencimiento no es válida.' };
                if (!/^\d{3,4}$/.test($c.find('.js-tarjeta-cvv').val())) return { ok: false, mensaje: 'El código de seguridad (CVV) no es válido.' };
                return { ok: true, metodo: metodo, ultimosDigitos: numero.slice(-4) };
            }
            if (metodo === 'EFECTIVO') return { ok: true, metodo: metodo, ultimosDigitos: null };
            const celular = String($c.find('.js-celular').val() || '');
            const operacion = $c.data('operacion') === 1 || $c.data('operacion') === '1' ? String($c.find('.js-operacion').val() || '').trim() : null;
            if (operacion === null) {
                if (!/^9\d{8}$/.test(celular)) return { ok: false, mensaje: 'Ingresa un celular válido de 9 dígitos que empiece con 9.' };
                return { ok: true, metodo: metodo, ultimosDigitos: celular.slice(-4) };
            }
            if (operacion.length < 4) return { ok: false, mensaje: 'Ingresa el número de operación del pago.' };
            return { ok: true, metodo: metodo, ultimosDigitos: /^\d{9}$/.test(celular) ? celular.slice(-4) : null, numeroOperacion: operacion };
        }
    };

    th.reserva = {
        cancelar: async function (id, esAdmin) {
            let info = null;
            try { info = await th.get('/Reserva/Reembolso/' + id); } catch (e) { info = null; }
            let texto = 'Esta acción no se puede deshacer.';
            if (info) {
                if (info.monto > 0) texto = 'Se reembolsará <strong>' + th.moneda(info.monto) + '</strong> del anticipo pagado.';
                else if (info.anticipo > 0) texto = 'Cancelas con menos de 24 horas de anticipación: <strong>no habrá reembolso</strong> del anticipo (' + th.moneda(info.anticipo) + ').';
            }
            const r = await Swal.fire({
                title: 'Cancelar la reserva', html: texto, icon: 'warning', input: 'textarea',
                inputLabel: esAdmin ? 'Motivo (obligatorio)' : 'Motivo (opcional)', inputAttributes: { maxlength: 200 },
                showCancelButton: true, reverseButtons: true, confirmButtonText: 'Sí, cancelar', cancelButtonText: 'Volver',
                inputValidator: (v) => (esAdmin && !String(v || '').trim() ? 'Indica el motivo de la cancelación.' : undefined)
            });
            if (!r.isConfirmed) return false;
            const res = await th.post('/Reserva/Cancelar', { idReserva: id, motivo: String(r.value || '').trim() });
            return th.resultado(res);
        },

        pagarSaldo: async function (id, saldo) {
            const r = await Swal.fire({
                title: 'Pagar saldo', showCancelButton: true, reverseButtons: true, confirmButtonText: 'Pagar ' + th.moneda(saldo), cancelButtonText: 'Cancelar',
                html: '<p>Saldo pendiente: <strong>' + th.moneda(saldo) + '</strong></p>' + th.pago.html(['TARJETA', 'YAPE', 'PLIN']),
                didOpen: () => th.pago.activar($(Swal.getHtmlContainer()).find('.js-pago')),
                preConfirm: function () {
                    const datos = th.pago.leer($(Swal.getHtmlContainer()).find('.js-pago'));
                    if (!datos.ok) { Swal.showValidationMessage(datos.mensaje); return false; }
                    return datos;
                }
            });
            if (!r.isConfirmed) return false;
            const res = await th.post('/Pago/PagarSaldo', { idReserva: id, metodo: r.value.metodo, ultimosDigitos: r.value.ultimosDigitos });
            return th.resultado(res);
        },

        calificar: async function (id) {
            let puntaje = 0;
            const r = await Swal.fire({
                title: 'Califica el servicio', showCancelButton: true, reverseButtons: true, confirmButtonText: 'Enviar', cancelButtonText: 'Cancelar',
                html: '<div class="mb-2" id="swEstrellas">' + [1, 2, 3, 4, 5].map((n) => '<button type="button" class="btn btn-link fs-2 p-0 text-warning sw-estrella" data-valor="' + n + '" aria-label="' + n + ' estrellas"><i class="bi bi-star"></i></button>').join('') + '</div>' +
                    '<textarea class="form-control" id="swComentario" rows="3" maxlength="500" placeholder="Cuéntanos tu experiencia (opcional)"></textarea>',
                didOpen: function () {
                    $('#swEstrellas').on('click', '.sw-estrella', function () {
                        puntaje = parseInt($(this).data('valor'), 10);
                        $('#swEstrellas .sw-estrella').each(function () { $(this).find('i').attr('class', parseInt($(this).data('valor'), 10) <= puntaje ? 'bi bi-star-fill' : 'bi bi-star'); });
                    });
                },
                preConfirm: function () {
                    if (puntaje < 1) { Swal.showValidationMessage('Selecciona de 1 a 5 estrellas.'); return false; }
                    return { puntuacion: puntaje, comentario: String($('#swComentario').val() || '').trim() };
                }
            });
            if (!r.isConfirmed) return false;
            const res = await th.post('/Calificacion/Registrar', { idReserva: id, puntuacion: r.value.puntuacion, comentario: r.value.comentario });
            return th.resultado(res);
        },

        contratarDeNuevo: async function (id) {
            const res = await th.postForm('/Reserva/ContratarDeNuevo/' + id, {});
            if (!th.resultado(res)) return false;
            setTimeout(() => { window.location.href = res.sinTecnico ? '/Tecnico/Buscar' : res.url; }, 900);
            return true;
        }
    };
})(jQuery);
