using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// O "cardápio": o que o serviço de episódios sabe fazer.
/// </summary>
public interface IEpisodioService
{
    // Lista todos os episódios
    Task<List<Episodio>> ListarAsync();
    // Devolve null se não existir
    Task<Episodio?> ObterAsync(int id);
    // Cadastra um episódio
    Task<Episodio> CriarAsync(Episodio episodio);
    // Devolve false se não existir
    Task<bool> AtualizarAsync(int id, Episodio episodioAtualizado);
    // Devolve false se não existir
    Task<bool> RemoverAsync(int id);
}
