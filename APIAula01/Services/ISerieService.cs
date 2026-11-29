using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// O "cardápio": o que o serviço de séries sabe fazer.
/// </summary>
public interface ISerieService
{
    // Lista todas, com os episódios
    Task<List<Serie>> ListarAsync();
    // Devolve null se não existir
    Task<Serie?> ObterAsync(int id);
    // Cadastra uma série
    Task<Serie> CriarAsync(Serie serie);
    // Devolve false se não existir
    Task<bool> AtualizarAsync(int id, Serie serieAtualizada);
    // Devolve false se não existir
    Task<bool> RemoverAsync(int id);
}
