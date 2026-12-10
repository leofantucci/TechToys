using System.ComponentModel;

namespace TechToysApp.Models;

public class VendaViewModel
{
    public int Id { get; set; }
    [DisplayName("Data/hora")] public DateTime Data_Hora { get; set; }
    [DisplayName("Cliente")] public string ClienteNome { get; set; } = string.Empty;
    public string Produtos { get; set; } = string.Empty;
    public string Embalagens { get; set; } = string.Empty;
    [DisplayName("Total (R$)")] public double Total { get; set; }
    [DisplayName("Custo (R$)")] public double Custo { get; set; }
    [DisplayName("Lucro (R$)")] public double LucroLiquido { get; set; }
}
