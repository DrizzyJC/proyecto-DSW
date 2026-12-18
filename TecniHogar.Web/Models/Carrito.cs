namespace TecniHogar.Web.Models;

public class ItemCarrito
{
    public string Tipo { get; set; } = "S";
    public int Id { get; set; }
    public int Cantidad { get; set; }
}

public class Carrito
{
    public int? IdTecnico { get; set; }
    public string? NombreTecnico { get; set; }
    public string? Fecha { get; set; }
    public string? Hora { get; set; }
    public List<ItemCarrito> Items { get; set; } = new();

    public int TotalItems => Items.Sum(i => i.Cantidad);
}
