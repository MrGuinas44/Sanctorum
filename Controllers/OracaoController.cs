using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sanctorum.Models;

namespace Sanctorum.Controllers;

public class OracaoController : Controller
{
    public IActionResult Index()
    {
        var oracao = new List<Oracao>
        {
            new Oracao(1, "Ave-Maria", "Ave Maria, cheia de graça, o Senhor é convosco, bendita sois vós entre as mulheres, e bendito é o fruto do vosso ventre, Jesus. Santa Maria, Mãe de Deus, rogai por nós, pecadores, agora e na hora da nossa morte. Amém."),
            new Oracao(2, "Glória ao Pai", "Glória ao Pai, e ao Filho e ao Espírito Santo, como era no príncipio agora e sempre, por todos os séculos dos séculos. Amém")
        };

        return View(oracao);
    }
}