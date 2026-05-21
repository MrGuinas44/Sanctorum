using System.Text.RegularExpressions;
using HtmlAgilityPack;
using Sanctorum.Models;

public class EvangelhoService
{
    public async Task<Evangelho> GetEvangelhoAsync()
    {
        var url = "https://www.arautos.org/secoes/servicos/evangelhodiario/evangelho-do-dia";
        var web = new HtmlWeb();
        var doc = await web.LoadFromWebAsync(url);

        var node = doc.DocumentNode.SelectSingleNode("/html/body/div[5]/div[2]/div/div[1]"); // adaptar seletor
        var texto = node.InnerText.Trim();
        texto = Regex.Replace(texto, @"&nbsp", "");
        texto = Regex.Replace(texto, @"\r?\n", "");
        var titulo = doc.DocumentNode.SelectSingleNode("/html/body/div[5]/div[1]/h1").InnerText.Trim(); // exemplo

        return new Evangelho(DateTime.Today, titulo, texto);
    }
}