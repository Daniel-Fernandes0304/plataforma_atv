using APIAula01.Models;
using APIAula01.Services;
using Microsoft.EntityFrameworkCore;

namespace APIAula01.Data;

// Acesso aos episódios no banco, usando Entity Framework Core
public class EpisodioRepositoryEf : IEpisodioRepository
{
    // Conexão com o banco, recebida por injeção de dependência
    private readonly AppDbContext _context;

    public EpisodioRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    // Busca todos os episódios no banco
    public async Task<List<Episodio>> ListarAsync()
    {
        return await _context.Episodios.ToListAsync();
    }

    // Busca um episódio pela chave primária
    public async Task<Episodio?> ObterAsync(int id)
    {
        return await _context.Episodios.FindAsync(id);
    }

    // Verifica se a série desse episódio existe
    public async Task<bool> SerieExisteAsync(int serieId)
    {
        return await _context.Series.AnyAsync(s => s.Id == serieId);
    }

    // Só anota a inclusão; quem grava é o SalvarAsync
    public void Adicionar(Episodio episodio)
    {
        _context.Episodios.Add(episodio);
    }

    // Só anota a remoção; quem grava é o SalvarAsync
    public void Remover(Episodio episodio)
    {
        _context.Episodios.Remove(episodio);
    }

    // Envia ao banco tudo o que foi anotado (INSERT, UPDATE, DELETE)
    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
