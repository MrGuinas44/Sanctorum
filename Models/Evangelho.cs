namespace Sanctorum.Models;

public class Evangelho
{
    public DateTime Data { get; set; }
    public string? Titulo { get; set; }
    public string? Texto { get; set; }

    public Evangelho(DateTime data, string titulo, string texto)
    {
        Data = data;
        Titulo = titulo;
        Texto = texto;
    }
}