using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace APIAula01.Models;

/// <summary>
/// Um episódio de uma série. É o lado "N" do relacionamento 1:N.
/// </summary>
public class Episodio
{
    // Chave primária (o EF reconhece pelo nome "Id")
    public int Id { get; set; }

    // Validações: se falharem, a API responde 400 sozinha
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "Temporada inválida.")]
    public int Temporada { get; set; }

    [Range(1, 1000, ErrorMessage = "Número de episódio inválido.")]
    public int Numero { get; set; }

    [Range(1, 600, ErrorMessage = "Duração inválida.")]
    public int DuracaoMinutos { get; set; }

    /// <summary>Chave estrangeira. int (e não int?): todo episódio pertence a uma série.</summary>
    public int SerieId { get; set; }

    // Navegação de volta para a série. JsonIgnore evita o ciclo
    // Serie -> Episodios -> Serie -> ... ao gerar o JSON.
    [JsonIgnore]
    public Serie? Serie { get; set; }
}
