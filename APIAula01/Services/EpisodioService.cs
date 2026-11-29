using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// Regras de negócio dos episódios.
/// </summary>
public class EpisodioService : IEpisodioService
{
    // O serviço conhece só a interface: não sabe qual banco é usado
    private readonly IEpisodioRepository _repositorio;

    public EpisodioService(IEpisodioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // await: pausa este método até o repositório responder
    public async Task<List<Episodio>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    // Devolve null quando o episódio não existe
    public async Task<Episodio?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    // Primeiro valida as regras; só depois grava
    public async Task<Episodio> CriarAsync(Episodio episodio)
    {
        await ValidarSerieAsync(episodio);

        episodio.Id = 0; // quem gera o Id é o banco
        _repositorio.Adicionar(episodio);
        await _repositorio.SalvarAsync();

        return episodio;
    }

    // Devolve false quando o episódio não existe
    public async Task<bool> AtualizarAsync(int id, Episodio episodioAtualizado)
    {
        var episodio = await _repositorio.ObterAsync(id);

        if (episodio is null)
        {
            return false;
        }

        await ValidarSerieAsync(episodioAtualizado);

        // Copia os novos valores; o EF percebe o que mudou
        episodio.Titulo = episodioAtualizado.Titulo;
        episodio.Temporada = episodioAtualizado.Temporada;
        episodio.Numero = episodioAtualizado.Numero;
        episodio.DuracaoMinutos = episodioAtualizado.DuracaoMinutos;
        episodio.SerieId = episodioAtualizado.SerieId;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando o episódio não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var episodio = await _repositorio.ObterAsync(id);

        if (episodio is null)
        {
            return false;
        }

        _repositorio.Remover(episodio);
        await _repositorio.SalvarAsync();

        return true;
    }

    // Regra: a série (lado "1") precisa existir
    private async Task ValidarSerieAsync(Episodio episodio)
    {
        if (!await _repositorio.SerieExisteAsync(episodio.SerieId))
        {
            throw new RegraDeNegocioException("A série informada não existe.");
        }
    }
}
