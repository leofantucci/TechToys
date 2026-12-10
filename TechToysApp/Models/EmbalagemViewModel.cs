using System.ComponentModel;

namespace TechToysApp.Models;

public class EmbalagemViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    [DisplayName("Dimensões L x C x A (mm)")] public string Dimensoes { get; set; } = string.Empty;
    [DisplayName("Preço (R$)")] public double Preco { get; set; }
    [Browsable(false)] public int FornecedorId { get; set; }
    [DisplayName("Fornecedor")] public string FornecedorNome { get; set; } = string.Empty;
}
