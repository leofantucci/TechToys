using System.ComponentModel;

namespace TechToysApp.Models;

public class MovimentacaoEstoqueViewModel
{
    public int Id { get; set; }
    [DisplayName("Data/hora")] public DateTime DataHora { get; set; }
    [DisplayName("Operação")] public string Operacao { get; set; } = string.Empty;
    [DisplayName("Tipo")] public string TipoItem { get; set; } = string.Empty;
    [DisplayName("Item")] public string NomeItem { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public string Unidade { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    [DisplayName("Referência")] public int? ReferenciaId { get; set; }
    [DisplayName("Usuário")] public string Usuario { get; set; } = string.Empty;
}
