using TechToysDomain;

namespace TechToysRepository
{
    /// <summary>
    /// Guarda o usuário que fez login no sistema (versão desktop: fica em memória
    /// enquanto a aplicação estiver aberta). Usado pela auditoria e pelas permissões.
    /// </summary>
    public class UsuarioAtualService
    {
        public int Id { get; private set; }
        public string Login { get; private set; } = "Sistema";
        public string Role { get; private set; } = string.Empty;

        public bool Autenticado => Id > 0;

        public void Entrar(Usuario usuario)
        {
            Id = usuario.Id;
            Login = usuario.Login;
            Role = (usuario.Role ?? string.Empty).Trim().ToLowerInvariant();
        }

        public void Sair()
        {
            Id = 0;
            Login = "Sistema";
            Role = string.Empty;
        }

        public string ObterUsuario() => Login;

        public string ObterPapel() => Role;

        public bool PossuiPapel(params string[] papeisPermitidos)
            => papeisPermitidos.Contains(Role, StringComparer.OrdinalIgnoreCase);

        public void ExigirPapel(params string[] papeisPermitidos)
        {
            if (!PossuiPapel(papeisPermitidos))
                throw new UnauthorizedAccessException("Você não possui permissão para executar esta operação.");
        }
    }
}
