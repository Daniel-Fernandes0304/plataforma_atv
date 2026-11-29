using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APIAula01.Models;

/// <summary>
/// Uma série do catálogo de streaming. É o lado "1" do relacionamento 1:N.
/// </summary>
public class Serie
{
    // Chave primária (o EF reconhece pelo nome "Id")
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    public string Genero { get; set; } = string.Empty;

    /// <summary>Serviço de streaming em que a série está disponível.</summary>
    public string Plataforma { get; set; } = string.Empty;

    [Range(1950, 2100, ErrorMessage = "Ano de lançamento inválido.")]
    public int AnoLancamento { get; set; }

    /// <summary>Indica se a série já foi assistida até o fim.</summary>
    public bool Assistida { get; set; }

    /// <summary>Nota de 0 a 10. Opcional: só depois de assistir.</summary>
    [Range(0, 10, ErrorMessage = "A nota deve estar entre 0 e 10.")]
    public double? Nota { get; set; }

    /// <summary>
    /// Propriedade de navegação: UMA série tem MUITOS episódios.
    /// Somente leitura na API: episódios são cadastrados em api/Episodios.
    /// </summary>
    [ReadOnly(true)]
    public List<Episodio> Episodios { get; set; } = new List<Episodio>();
}
