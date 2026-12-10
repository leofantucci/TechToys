using System.ComponentModel;

namespace TechToysApp.Models;

public class MateriaPrimaViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    [Browsable(false)] public int FornecedorId { get; set; }
    [DisplayName("Fornecedor")] public string FornecedorNome { get; set; } = string.Empty;
    [DisplayName("Peso de compra (g)")] public int Peso_compra { get; set; }
    [DisplayName("Preço de compra (R$)")] public double Preco_compra { get; set; }
    [DisplayName("Preço por grama (R$)")] public double PrecoGrama { get; set; }
}
