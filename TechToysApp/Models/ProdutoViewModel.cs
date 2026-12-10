using System.ComponentModel;

namespace TechToysApp.Models;

public class ProdutoViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    [DisplayName("Composição")] public string Composicao { get; set; } = string.Empty;
    [DisplayName("Valor de venda (R$)")] public double Valor_Venda { get; set; }
    [DisplayName("Custo (R$)")] public double CustoTotal { get; set; }
    [DisplayName("Lucro (R$)")] public double LucroLiquido { get; set; }
    public bool Ativo { get; set; }
}
