using System.ComponentModel;

namespace TechToysApp.Models;

public class AuditoriaViewModel
{
    public int Id { get; set; }
    [DisplayName("Data/hora")] public DateTime DataHora { get; set; }
    [DisplayName("Usuário")] public string Usuario { get; set; } = string.Empty;
    [DisplayName("Operação")] public string Operacao { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    [DisplayName("ID do registro")] public int EntidadeId { get; set; }
    [DisplayName("Campos")] public string Campos { get; set; } = string.Empty;
}
