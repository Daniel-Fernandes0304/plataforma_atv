using APIAula01.Models;
using Microsoft.EntityFrameworkCore;

namespace APIAula01.Data;

/// <summary>
/// A "porta" da API para o banco de dados.
/// </summary>
public class AppDbContext : DbContext
{
    // As opções (qual banco usar e onde ele está) vêm do Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Cada DbSet vira uma tabela no banco.
    public DbSet<Serie> Series => Set<Serie>();
    public DbSet<Episodio> Episodios => Set<Episodio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // RELACIONAMENTO 1:N
        modelBuilder.Entity<Serie>()
            .HasMany(s => s.Episodios)          // uma série tem muitos episódios
            .WithOne(e => e.Serie)              // cada episódio tem uma série
            .HasForeignKey(e => e.SerieId)      // Chave estrangeira na tabela Episodios
            .IsRequired()                       // não existe episódio sem série
            .OnDelete(DeleteBehavior.Cascade);  // apagar a série apaga os episódios

        // Dados iniciais para testes. O EF só insere se a tabela estiver vazia.
        modelBuilder.Entity<Serie>().HasData(
            new Serie { Id = 1, Titulo = "Stranger Things", Genero = "Ficção científica", Plataforma = "Netflix", AnoLancamento = 2016, Assistida = true, Nota = 9 },
            new Serie { Id = 2, Titulo = "The Last of Us", Genero = "Drama", Plataforma = "HBO Max", AnoLancamento = 2023, Assistida = false },
            new Serie { Id = 3, Titulo = "The Boys", Genero = "Ação", Plataforma = "Prime Video", AnoLancamento = 2019, Assistida = false });

        // SerieId diz a qual série cada episódio pertence
        modelBuilder.Entity<Episodio>().HasData(
            new Episodio { Id = 1, SerieId = 1, Temporada = 1, Numero = 1, Titulo = "Chapter One: The Vanishing of Will Byers", DuracaoMinutos = 49 },
            new Episodio { Id = 2, SerieId = 1, Temporada = 1, Numero = 2, Titulo = "Chapter Two: The Weirdo on Maple Street", DuracaoMinutos = 56 },
            new Episodio { Id = 3, SerieId = 2, Temporada = 1, Numero = 1, Titulo = "When You're Lost in the Darkness", DuracaoMinutos = 81 },
            new Episodio { Id = 4, SerieId = 3, Temporada = 1, Numero = 1, Titulo = "The Name of the Game", DuracaoMinutos = 60 });
    }
}
