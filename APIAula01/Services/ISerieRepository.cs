using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// O que o serviço precisa saber sobre as séries guardadas.
/// Fica junto do serviço: quem define o contrato é quem precisa dele.
/// Repare: nada aqui fala de banco, SQL ou Entity Framework.
/// </summary>
public interface ISerieRepository
{
    // Devolvem a série junto com os episódios dela
    Task<List<Serie>> ListarAsync();
    Task<Serie?> ObterAsync(int id);

    // "Existe uma série com este título nesta plataforma?" (regra 1)
    Task<bool> ExisteAsync(string titulo, string plataforma, int? idIgnorado);

    // Só anotam a mudança: não vão ao banco, por isso não são assíncronos
    void Adicionar(Serie serie);
    void Remover(Serie serie);

    // Grava de uma vez tudo o que foi adicionado, alterado ou removido
    Task SalvarAsync();
}
