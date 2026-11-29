using APIAula01.Models;
using APIAula01.Services;
using Microsoft.EntityFrameworkCore;

namespace APIAula01.Data;

/// <summary>
/// Implementação do contrato usando Entity Framework Core.
/// </summary>
public class SerieRepositoryEf : ISerieRepository
{
    // Conexão com o banco, recebida por injeção de dependência
    private readonly AppDbContext _context;

    public SerieRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    // Include: traz os episódios junto com a série (JOIN)
    public async Task<List<Serie>> ListarAsync()
    {
        return await _context.Series.Include(s => s.Episodios).ToListAsync();
    }

    // Busca uma série pelo Id; devolve null se não achar
    public async Task<Serie?> ObterAsync(int id)
    {
        return await _context.Series
            .Include(s => s.Episodios)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // Já existe uma série com esse título nessa plataforma?
    public async Task<bool> ExisteAsync(string titulo, string plataforma, int? idIgnorado)
    {
        return await _context.Series.AnyAsync(s =>
            s.Titulo == titulo &&
            s.Plataforma == plataforma &&
            (idIgnorado == null || s.Id != idIgnorado));
    }

    // Só anota a inclusão; quem grava é o SalvarAsync
    public void Adicionar(Serie serie)
    {
        _context.Series.Add(serie);
    }

    // Só anota a remoção; quem grava é o SalvarAsync
    public void Remover(Serie serie)
    {
        _context.Series.Remove(serie);
    }

    // Envia ao banco tudo o que foi anotado (INSERT, UPDATE, DELETE)
    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
