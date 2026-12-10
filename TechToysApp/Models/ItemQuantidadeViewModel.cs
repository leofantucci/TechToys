using System.ComponentModel;

namespace TechToysApp.Models;

/// <summary>Linha das grades internas (matérias-primas da peça, peças do produto, itens da venda).</summary>
public class ItemQuantidadeViewModel
{
    [Browsable(false)] public int ItemId { get; set; }
    public string Item { get; set; } = string.Empty;
    public double Quantidade { get; set; }
    [DisplayName("Valor unitário (R$)")] public double ValorUnitario { get; set; }
    [DisplayName("Subtotal (R$)")] public double Subtotal => Quantidade * ValorUnitario;
}
