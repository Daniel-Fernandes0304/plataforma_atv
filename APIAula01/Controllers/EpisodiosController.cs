using APIAula01.Models;
using APIAula01.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIAula01.Controllers;

/// <summary>
/// O "garçom": recebe a requisição, chama o serviço e escolhe a resposta HTTP.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class EpisodiosController : ControllerBase
{
    // O controller conhece só a interface, não a classe concreta
    private readonly IEpisodioService _servico;

    // Injeção de dependência: o ASP.NET entrega o serviço pronto
    public EpisodiosController(IEpisodioService servico)
    {
        _servico = servico;
    }

    // GET: api/Episodios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Episodio>>> GetEpisodios()
    {
        return Ok(await _servico.ListarAsync());
    }

    // GET: api/Episodios/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Episodio>> GetEpisodio(int id)
    {
        var episodio = await _servico.ObterAsync(id);

        if (episodio is null)
        {
            return NotFound();
        }

        return Ok(episodio);
    }

    // POST: api/Episodios
    [HttpPost]
    public async Task<ActionResult<Episodio>> PostEpisodio(Episodio episodio)
    {
        try
        {
            var criado = await _servico.CriarAsync(episodio);
           
            return CreatedAtAction(nameof(GetEpisodio), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT: api/Episodios/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEpisodio(int id, Episodio episodioAtualizado)
    {
        try
        {
            var atualizado = await _servico.AtualizarAsync(id, episodioAtualizado);

            if (!atualizado)
            {
                return NotFound();
            }

            
            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/Episodios/5
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEpisodio(int id)
    {
        var removido = await _servico.RemoverAsync(id);

        if (!removido)
        {
            return NotFound();
        }

        return NoContent();
    }
}
