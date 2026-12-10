using System.ComponentModel;

namespace TechToysApp.Models;

public class ImpressoraViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    [DisplayName("Consumo (kWh)")] public double Kwh { get; set; }

    public string Descricao => $"{Nome} - {Modelo}";
}
