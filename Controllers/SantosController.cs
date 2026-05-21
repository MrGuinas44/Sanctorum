using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sanctorum.Models;

namespace Sanctorum.Controllers;

public class SantosController : Controller
{
    private readonly SantoService _service;

    public SantosController(SantoService service)
    {
        _service = service;
    }
    public async Task<IActionResult> Index()
    {
        // var santos = new List<Santo>
        // {
        //     new Santo (1, "Santo Antão", "Pai do Monasticismo", "17 de janeiro",  "Eremitas", "/img/santo-antao.jpg" ),
        //     new Santo(2, "Santa Teresinha", "Pequena flor", "1 de outubro", "Missionarios", "/img/Santa-Teresinha.jpg"),
        //     new Santo(3, "São Francisco", "Amigo dos pobres e dos animais", "4 de outubro", "Animais", "/img/Sao-Francisco.jpg"),
        //     new Santo(4, "Santa Gemma Galgani", "Flor da Paixão", "11 de abril", "Farmaceutícos e estudantes", "/img/Santa-Gemma-Galgani.jpg"),
        //     new Santo(5, "São João", "Apóstolo amado", "27 de dezembro", "Teólogos", "/img/sao-joao.jpg")
        // };
        var santos = await _service.GetSantoAsync();
        return View(santos);
    }

    public async Task<IActionResult> Santo()
    {
        var santos = await _service.GetSantoAsync();
        return View(santos);
    }
}
