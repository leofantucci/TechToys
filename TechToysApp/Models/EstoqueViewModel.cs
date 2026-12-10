using System.ComponentModel;

namespace TechToysApp.Models;

public class EstoqueViewModel
{
    [Browsable(false)] public string TipoItem { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    [DisplayName("ID")] public int Id { get; set; }
    public string Item { get; set; } = string.Empty;
    [DisplayName("Quantidade em estoque")] public decimal Quantidade { get; set; }
    public string Unidade { get; set; } = string.Empty;

    public string Descricao => $"#{Id} - {Item} (Estoque: {Quantidade:0.###} {Unidade})";
}
