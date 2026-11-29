using APIAula01.Models;
using APIAula01.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIAula01.Controllers;

/// <summary>
/// O "garçom": recebe a requisição, chama o serviço e escolhe a resposta HTTP.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class SeriesController : ControllerBase
{
    // O controller conhece só a interface, não a classe concreta
    private readonly ISerieService _servico;

    // Injeção de dependência: o ASP.NET entrega o serviço pronto
    public SeriesController(ISerieService servico)
    {
        _servico = servico;
    }

    // GET: api/Series
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Serie>>> GetSeries()
    {
        return Ok(await _servico.ListarAsync());
    }

    // GET: api/Series/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Serie>> GetSerie(int id)
    {
        var serie = await _servico.ObterAsync(id);

        if (serie is null)
        {
            return NotFound(); // null -> 404
        }

        return Ok(serie);
    }

    // POST: api/Series
    [HttpPost]
    public async Task<ActionResult<Serie>> PostSerie(Serie serie)
    {
        try
        {
            var criada = await _servico.CriarAsync(serie);
            // 201 Created + o endereço (Location) da nova série
            return CreatedAtAction(nameof(GetSerie), new { id = criada.Id }, criada);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message); // regra quebrada -> 400
        }
    }

    // PUT: api/Series/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSerie(int id, Serie serieAtualizada)
    {
        try
        {
            var atualizada = await _servico.AtualizarAsync(id, serieAtualizada);

            if (!atualizada)
            {
                return NotFound(); // false -> 404
            }

            // 204: deu certo e não há nada para devolver
            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE: api/Series/5
    // 404 se não existir; 204 se foi removida
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSerie(int id)
    {
        var removida = await _servico.RemoverAsync(id);

        if (!removida)
        {
            return NotFound();
        }

        return NoContent();
    }
}
