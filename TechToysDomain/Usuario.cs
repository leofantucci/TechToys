using TechToysDomain.Base;

namespace TechToysDomain
{
    public class Usuario : BaseEntity
    {
        public bool Ativo { get; set; } = true;
        public DateTime? ExcluidoEm { get; set; }
        public string Login { get; set; } = string.Empty;
        // Mantido para compatibilidade com contas legadas; novas contas usam somente SenhaHash.
        public string Senha { get; set; } = string.Empty;
        public string? SenhaHash { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
