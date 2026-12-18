using System.Text.Json;
using TecniHogar.Web.Models;
using TecniHogar.Web.Repositories;

namespace TecniHogar.Web.Services;

public interface ICarritoService
{
    Carrito Obtener(ISession sesion);
    void Guardar(ISession sesion, Carrito carrito);
    void Vaciar(ISession sesion);
    Task<ResultadoOperacion> AgregarAsync(ISession sesion, string tipo, int id, int cantidad);
    Task<ResultadoOperacion> ActualizarAsync(ISession sesion, string tipo, int id, int cantidad);
    ResultadoOperacion Quitar(ISession sesion, string tipo, int id);
    Task<ResultadoOperacion> SeleccionarTecnicoAsync(ISession sesion, int idTecnico, string? fecha, string? hora);
    Task<ResultadoOperacion> CargarDesdeReservaAsync(ISession sesion, int idReserva, int idCliente);
}

public class CarritoService : ICarritoService
{
    private const string Clave = "carrito";
    private const int MaximoServicio = 10;

    private readonly IServicioRepository _servicios;
    private readonly IMaterialRepository _materiales;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IReservaRepository _reservas;
    private readonly ICotizacionService _cotizacion;

    public CarritoService(IServicioRepository servicios, IMaterialRepository materiales, ITecnicoRepository tecnicos,
        IReservaRepository reservas, ICotizacionService cotizacion)
    {
        _servicios = servicios;
        _materiales = materiales;
        _tecnicos = tecnicos;
        _reservas = reservas;
        _cotizacion = cotizacion;
    }

    public Carrito Obtener(ISession sesion)
    {
        var json = sesion.GetString(Clave);
        if (string.IsNullOrEmpty(json)) return new Carrito();
        try { return JsonSerializer.Deserialize<Carrito>(json) ?? new Carrito(); }
        catch (JsonException) { return new Carrito(); }
    }

    public void Guardar(ISession sesion, Carrito carrito) => sesion.SetString(Clave, JsonSerializer.Serialize(carrito));

    public void Vaciar(ISession sesion) => sesion.Remove(Clave);

    public async Task<ResultadoOperacion> AgregarAsync(ISession sesion, string tipo, int id, int cantidad)
    {
        if (cantidad < 1) return new ResultadoOperacion(false, "La cantidad debe ser al menos 1.");
        var carrito = Obtener(sesion);
        var existente = carrito.Items.FirstOrDefault(i => i.Tipo == tipo && i.Id == id);
        var nueva = (existente?.Cantidad ?? 0) + cantidad;
        var mensaje = "Agregado al carrito.";

        if (tipo == "S")
        {
            var servicio = await _servicios.ObtenerAsync(id);
            if (servicio is null || !servicio.Estado || !servicio.EspecialidadActiva)
                return new ResultadoOperacion(false, "El servicio no está disponible.");
            if (carrito.IdTecnico is int idTecnico && !await TecnicoAtiendeAsync(idTecnico, servicio.IdEspecialidad))
                return new ResultadoOperacion(false, "El servicio no corresponde a las especialidades del técnico elegido.");
            if (nueva > MaximoServicio)
            {
                nueva = MaximoServicio;
                mensaje = $"Cada servicio admite hasta {MaximoServicio} unidades; se ajustó la cantidad.";
            }
        }
        else if (tipo == "M")
        {
            var material = await _materiales.ObtenerAsync(id);
            if (material is null || !material.Estado || !material.EspecialidadActiva)
                return new ResultadoOperacion(false, "El material no está disponible.");
            if (material.Stock <= 0) return new ResultadoOperacion(false, "El material está agotado.");
            if (nueva > material.Stock)
            {
                nueva = material.Stock;
                mensaje = $"Se ajustó a la cantidad disponible en stock ({material.Stock}).";
            }
        }
        else
        {
            return new ResultadoOperacion(false, "El tipo de ítem no es válido.");
        }

        if (existente is null) carrito.Items.Add(new ItemCarrito { Tipo = tipo, Id = id, Cantidad = nueva });
        else existente.Cantidad = nueva;
        Guardar(sesion, carrito);
        return new ResultadoOperacion(true, mensaje);
    }

    public async Task<ResultadoOperacion> ActualizarAsync(ISession sesion, string tipo, int id, int cantidad)
    {
        if (cantidad < 1) return Quitar(sesion, tipo, id);
        var carrito = Obtener(sesion);
        var item = carrito.Items.FirstOrDefault(i => i.Tipo == tipo && i.Id == id);
        if (item is null) return new ResultadoOperacion(false, "El ítem no está en el carrito.");
        var mensaje = "Cantidad actualizada.";
        if (tipo == "S" && cantidad > MaximoServicio)
        {
            cantidad = MaximoServicio;
            mensaje = $"Cada servicio admite hasta {MaximoServicio} unidades; se ajustó la cantidad.";
        }
        if (tipo == "M")
        {
            var material = await _materiales.ObtenerAsync(id);
            if (material is null || material.Stock <= 0) return Quitar(sesion, tipo, id);
            if (cantidad > material.Stock)
            {
                cantidad = material.Stock;
                mensaje = $"Se ajustó a la cantidad disponible en stock ({material.Stock}).";
            }
        }
        item.Cantidad = cantidad;
        Guardar(sesion, carrito);
        return new ResultadoOperacion(true, mensaje);
    }

    public ResultadoOperacion Quitar(ISession sesion, string tipo, int id)
    {
        var carrito = Obtener(sesion);
        carrito.Items.RemoveAll(i => i.Tipo == tipo && i.Id == id);
        Guardar(sesion, carrito);
        return new ResultadoOperacion(true, "Ítem eliminado del carrito.");
    }

    public async Task<ResultadoOperacion> SeleccionarTecnicoAsync(ISession sesion, int idTecnico, string? fecha, string? hora)
    {
        var perfil = await _tecnicos.ObtenerPerfilAsync(idTecnico, true);
        if (perfil is null) return new ResultadoOperacion(false, "El técnico no está disponible.");
        var carrito = Obtener(sesion);
        if (carrito.Items.Any(i => i.Tipo == "S"))
        {
            var cotizacion = await _cotizacion.CalcularAsync(carrito, null);
            var incompatibles = cotizacion.Servicios
                .Where(s => perfil.Especialidades.All(e => e.IdEspecialidad != s.IdEspecialidad))
                .Select(s => s.Nombre)
                .ToList();
            if (incompatibles.Count > 0)
                return new ResultadoOperacion(false, "El técnico no atiende estos servicios del carrito: " + string.Join(", ", incompatibles) + ". Quítalos o elige otro técnico.");
        }
        carrito.IdTecnico = idTecnico;
        carrito.NombreTecnico = $"{perfil.Nombres} {perfil.Apellidos}";
        carrito.Fecha = string.IsNullOrWhiteSpace(fecha) ? null : fecha;
        carrito.Hora = string.IsNullOrWhiteSpace(hora) ? null : hora;
        Guardar(sesion, carrito);
        return new ResultadoOperacion(true, "Técnico seleccionado.");
    }

    public async Task<ResultadoOperacion> CargarDesdeReservaAsync(ISession sesion, int idReserva, int idCliente)
    {
        var datos = await _reservas.ObtenerParaRepetirAsync(idReserva, idCliente);
        if (datos is null) return new ResultadoOperacion(false, "La reserva no existe.");
        var carrito = new Carrito();
        var omitidos = new List<string>();
        foreach (var servicio in datos.Servicios)
        {
            if (servicio.Vigente) carrito.Items.Add(new ItemCarrito { Tipo = "S", Id = servicio.IdServicio, Cantidad = Math.Clamp(servicio.Cantidad, 1, MaximoServicio) });
            else omitidos.Add(servicio.Nombre);
        }
        foreach (var material in datos.Materiales)
        {
            if (material.Vigente) carrito.Items.Add(new ItemCarrito { Tipo = "M", Id = material.IdMaterial, Cantidad = Math.Min(material.Cantidad, material.Stock) });
            else omitidos.Add(material.Nombre);
        }
        if (carrito.Items.Count == 0) return new ResultadoOperacion(false, "Ningún ítem de la reserva está vigente.");
        var mensaje = omitidos.Count > 0 ? "Se omitieron ítems no disponibles: " + string.Join(", ", omitidos) + "." : "Ítems cargados al carrito.";
        if (datos.TecnicoVisible)
        {
            var perfil = await _tecnicos.ObtenerPerfilAsync(datos.IdTecnico, true);
            if (perfil is not null)
            {
                carrito.IdTecnico = datos.IdTecnico;
                carrito.NombreTecnico = $"{perfil.Nombres} {perfil.Apellidos}";
            }
        }
        if (carrito.IdTecnico is null) mensaje += " El técnico ya no está disponible: busca otro para continuar.";
        Guardar(sesion, carrito);
        return new ResultadoOperacion(true, mensaje);
    }

    private async Task<bool> TecnicoAtiendeAsync(int idTecnico, int idEspecialidad)
    {
        var perfil = await _tecnicos.ObtenerPerfilAsync(idTecnico, false);
        return perfil is not null && perfil.Especialidades.Any(e => e.IdEspecialidad == idEspecialidad);
    }
}
