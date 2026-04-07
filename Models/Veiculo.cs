namespace RevendaCarrosApi.Models;

// Usando 'record' para imutabilidade e performance no C# 14
public record Veiculo
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Marca { get; init; }
    public required string Modelo { get; init; }

    public int Ano { get; init; }
    public decimal Preco { get; init; }
    public int Quilometragem { get; init; }
    public string? Cor { get; init; }

    // Campo estratégico para o seu Agente de IA no WhatsApp
    // Aqui você descreve detalhes que a busca comum não pega
    public string? DescricaoExperiencia { get; init; }

    // Tags para o filtro inteligente (Ex: ["familia", "economico", "automatico"])
    public List<string> Tags { get; init; } = [];

    public DateTime DataCadastro { get; init; } = DateTime.UtcNow;
}