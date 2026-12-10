using System.ComponentModel;

namespace TechToysApp.Models;

public class ClienteViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    [DisplayName("Tipo")] public string TipoCliente { get; set; } = string.Empty;
    [DisplayName("CPF/CNPJ")] public string Documento { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    [DisplayName("E-mail")] public string? Email { get; set; }
    public string? Cidade { get; set; }
    [DisplayName("UF")] public string? Estado { get; set; }
}
