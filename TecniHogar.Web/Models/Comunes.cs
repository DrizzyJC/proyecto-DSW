namespace TecniHogar.Web.Models;

public record ResultadoOperacion(bool Ok, string Mensaje, int Id = 0);

public record ResultadoReserva(int Id, string? Numero, string Mensaje);

public class Paginado<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Pagina { get; set; } = 1;
    public int Tam { get; set; } = 10;
}
