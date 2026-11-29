using APIAula01.Models;

namespace APIAula01.Services;

/// <summary>
/// O "cozinheiro": conhece as regras do negócio.
/// Não sabe nada de HTTP nem de Entity Framework.
/// </summary>
public class SerieService : ISerieService
{
    // O serviço conhece só a interface: não sabe qual banco é usado
    private readonly ISerieRepository _repositorio;

    public SerieService(ISerieRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // await: pausa este método até o repositório responder
    public async Task<List<Serie>> ListarAsync()
    {
        return await _repositorio.ListarAsync();
    }

    // Devolve null quando a série não existe
    public async Task<Serie?> ObterAsync(int id)
    {
        return await _repositorio.ObterAsync(id);
    }

    // Primeiro valida as regras; só depois grava
    public async Task<Serie> CriarAsync(Serie serie)
    {
        await ValidarRegrasAsync(serie, idIgnorado: null);

        // O Id é gerado pelo banco
        serie.Id = 0;
        serie.Episodios = new List<Episodio>(); // episódios são cadastrados em api/Episodios
        _repositorio.Adicionar(serie);
        await _repositorio.SalvarAsync();

        return serie;
    }

    // Devolve false quando a série não existe
    public async Task<bool> AtualizarAsync(int id, Serie serieAtualizada)
    {
        var serie = await _repositorio.ObterAsync(id);

        if (serie is null)
        {
            return false;
        }

        await ValidarRegrasAsync(serieAtualizada, idIgnorado: id);

        // Copia os novos valores; o EF percebe o que mudou
        serie.Titulo = serieAtualizada.Titulo;
        serie.Genero = serieAtualizada.Genero;
        serie.Plataforma = serieAtualizada.Plataforma;
        serie.AnoLancamento = serieAtualizada.AnoLancamento;
        serie.Assistida = serieAtualizada.Assistida;
        serie.Nota = serieAtualizada.Nota;

        await _repositorio.SalvarAsync();

        return true;
    }

    // Devolve false quando a série não existe
    public async Task<bool> RemoverAsync(int id)
    {
        var serie = await _repositorio.ObterAsync(id);

        if (serie is null)
        {
            return false;
        }

        _repositorio.Remover(serie); // os episódios vão junto (Cascade)
        await _repositorio.SalvarAsync();

        return true;
    }

    // As regras de negócio moram aqui, num lugar só.
    // idIgnorado: no PUT, a própria série não conta como duplicada.
    private async Task ValidarRegrasAsync(Serie serie, int? idIgnorado)
    {
        // Regra 1: o serviço pergunta; o repositório só responde
        if (await _repositorio.ExisteAsync(serie.Titulo, serie.Plataforma, idIgnorado))
        {
            throw new RegraDeNegocioException("Já existe uma série com esse título nessa plataforma.");
        }

        // Regra 2: o ano não pode estar no futuro
        if (serie.AnoLancamento > DateTime.Now.Year)
        {
            throw new RegraDeNegocioException("O ano de lançamento não pode estar no futuro.");
        }

        // Regra 3: só pode ter nota se já foi assistida
        if (serie.Nota is not null && !serie.Assistida)
        {
            throw new RegraDeNegocioException("Só é possível dar nota a uma série assistida.");
        }
    }
}
