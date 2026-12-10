using System.ComponentModel;

namespace TechToysApp.Models;

public class FornecedorViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    [DisplayName("E-mail")] public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
}
