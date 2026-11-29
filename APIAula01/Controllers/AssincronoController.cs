using Microsoft.AspNetCore.Mvc;

namespace APIAula01.Controllers;

/// <summary>
/// Demonstração da pesquisa: as duas rotas "esperam" 1 segundo (simulando um
/// banco ou serviço lento), mas só uma devolve a thread enquanto espera.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class AssincronoController : ControllerBase
{
    // GET: api/Assincrono/aguardando -> a thread volta ao pool durante a espera
    [HttpGet("aguardando")]
    public async Task<IActionResult> Aguardando()
    {
        var antes = Environment.CurrentManagedThreadId;

        // Espera SEM ocupar a thread: ela pode atender outra requisição
        await Task.Delay(1000);

        var depois = Environment.CurrentManagedThreadId; // pode ser outra thread
        return Ok(new { threadAntes = antes, threadDepois = depois });
    }

    // GET: api/Assincrono/bloqueando -> a thread fica presa
    [HttpGet("bloqueando")]
    public IActionResult Bloqueando()
    {
        var antes = Environment.CurrentManagedThreadId;

        // Espera OCUPANDO a thread: ela não atende mais ninguém
        Thread.Sleep(1000);

        var depois = Environment.CurrentManagedThreadId; // sempre a mesma
        return Ok(new { threadAntes = antes, threadDepois = depois });
    }
}
