using System.ComponentModel;

namespace TechToysApp.Models;

public class UsuarioViewModel
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    [DisplayName("Cargo")] public string Role { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
