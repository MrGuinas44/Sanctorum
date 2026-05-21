using System.Text.RegularExpressions;
using HtmlAgilityPack;
using Sanctorum.Models;

public class SantoService
{
    private const string BaseUrl = "https://santossanctorum.blogspot.com/";

    public async Task<List<Santo>> GetSantoAsync(int limite = 5)
    {
        var santos = new List<Santo>();
        //var url = "https://santossanctorum.blogspot.com/search/label/SANTO%20ANT%C3%83O";
        var web = new HtmlWeb();
        var doc = await web.LoadFromWebAsync(BaseUrl);

        var links = doc.DocumentNode.SelectNodes("//*[@id='Label1']/div/ul/li/a");
        if(links == null) return santos;

        foreach(var link in links.Take(limite))
        {
            string url = link.GetAttributeValue("href", "");

            var santoDoc = await web.LoadFromWebAsync(url);

            var patronoNode = santoDoc.DocumentNode.SelectSingleNode("//h3");
            var titleNode = santoDoc.DocumentNode.SelectSingleNode("//h3");
            var dateNode = santoDoc.DocumentNode.SelectSingleNode("//h3");
            var conteudNode = santoDoc.DocumentNode.SelectSingleNode("//*[@id='Blog1']/div[1]/div[3]/div/div/div");
            var imagemUrl = santoDoc.DocumentNode.SelectSingleNode("//*[@id='post-body-8605468807197167562']/div[1]/img");

            if (titleNode == null || conteudNode == null)
                continue;

            santos.Add(new Santo
            {
                Nome = titleNode.InnerText.Trim(),
                Descricao = conteudNode.InnerText.Trim(),
                DataLiturgica = dateNode.InnerText.Trim(),
                PatronoDe = patronoNode.InnerText.Trim(),
                ImagemUrl = imagemUrl?.GetAttributeValue("src", "")
            });
        }
        return santos;

    }
}