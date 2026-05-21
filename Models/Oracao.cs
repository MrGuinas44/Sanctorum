namespace Sanctorum.Models;

public class Oracao
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public string? Texto { get; set; }

    public Oracao(int id, string titulo, string texto)
    {
        Id = id;
        Titulo = titulo;
        Texto = texto;
    } 
}