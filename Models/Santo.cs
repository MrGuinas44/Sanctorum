namespace Sanctorum.Models;

public class Santo
{
    public string? Nome { get; set; }
    public string? Descricao { get; set; }
    public string? DataLiturgica { get; set; }
    public string? PatronoDe { get; set; }
    public string? ImagemUrl { get; set; }

    public Santo()
    {
    }

    public Santo(string nome, string descricao, string dataLiturgica, string patronoDe, string imagemUrl)
    {
        Nome = nome;
        Descricao = descricao;
        DataLiturgica = dataLiturgica;
        PatronoDe = patronoDe;
        ImagemUrl = imagemUrl;
        
    }
}