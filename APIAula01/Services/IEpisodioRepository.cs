using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// O que o serviço precisa saber sobre os episódios guardados.
/// </summary>
public interface IEpisodioRepository
{
    // Lista todos os episódios
    Task<List<Episodio>> ListarAsync();
    Task<Episodio?> ObterAsync(int id);
    // A série do episódio precisa existir
    Task<bool> SerieExisteAsync(int serieId);

    // Só anotam a mudança: não vão ao banco, por isso não são assíncronos
    void Adicionar(Episodio episodio);
    void Remover(Episodio episodio);

    // Grava de uma vez tudo o que foi anotado
    Task SalvarAsync();
}
