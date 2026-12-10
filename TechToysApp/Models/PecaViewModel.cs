using System.ComponentModel;

namespace TechToysApp.Models;

public class PecaViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    [DisplayName("Impressora")] public string ImpressoraNome { get; set; } = string.Empty;
    [DisplayName("Matérias-primas")] public string MateriasPrimas { get; set; } = string.Empty;
    [DisplayName("Peso (g)")] public double Peso_Impressao { get; set; }
    [DisplayName("Tempo (min)")] public double Tempo_Impressao { get; set; }
    [DisplayName("Custo (R$)")] public double CustoTotal { get; set; }
    public bool Ativo { get; set; }
}
