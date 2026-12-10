using FluentValidation;
using Microsoft.AspNetCore.Identity;
using TechToysDomain;
using TechToysRepository;
using TechToysRepository.Context;
using TechToysService.Validators;

namespace TechToysService.Services
{
    /// <summary>
    /// Login e gestão de usuários (portado do RepositorioTechToys do projeto web).
    /// As senhas são guardadas apenas como hash (PasswordHasher, o mesmo do ASP.NET Identity).
    /// </summary>
    public class UsuarioService
    {
        private static readonly string[] Cargos = { "admin", "gerente", "funcionario" };

        private readonly MyDBContext _db;
        private readonly UsuarioAtualService _usuarioAtual;
        private readonly PasswordHasher<Usuario> _hasher = new();

        public UsuarioService(MyDBContext db, UsuarioAtualService usuarioAtual)
        {
            _db = db;
            _usuarioAtual = usuarioAtual;
        }

        public bool ExisteUsuario() => _db.Usuario.Any();

        public Usuario? ValidarUsuario(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(senha) || login.Length > 100 || senha.Length > 1024)
                return null;

            var usuario = _db.Usuario.FirstOrDefault(u => u.Login.ToLower() == login.Trim().ToLower());
            if (usuario == null || !usuario.Ativo) return null;

            bool valido = false;
            if (!string.IsNullOrWhiteSpace(usuario.SenhaHash))
            {
                var resultado = _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
                valido = resultado != PasswordVerificationResult.Failed;

                if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    usuario.SenhaHash = _hasher.HashPassword(usuario, senha);
                    _db.SaveChanges();
                }
            }
            else
            {
                var sha256 = Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(senha)));
                valido = string.Equals(usuario.Senha, senha, StringComparison.Ordinal) ||
                         string.Equals(usuario.Senha, sha256, StringComparison.Ordinal);

                if (valido)
                {
                    usuario.SenhaHash = _hasher.HashPassword(usuario, senha);
                    usuario.Senha = string.Empty;
                    _db.SaveChanges();
                }
            }

            if (valido)
            {
                var roleNormalizada = (usuario.Role ?? string.Empty).Trim().ToLowerInvariant();
                if (!Cargos.Contains(roleNormalizada)) return null;
                if (usuario.Role != roleNormalizada) { usuario.Role = roleNormalizada; _db.SaveChanges(); }
            }

            return valido ? usuario : null;
        }

        /// <summary>Registra somente logins concluídos com sucesso (a senha nunca vai para o histórico).</summary>
        public void RegistrarLogin(Usuario usuario)
        {
            _db.Auditoria.Add(new Auditoria
            {
                Entidade = "Sessão",
                EntidadeId = usuario.Id,
                Operacao = "Login realizado",
                Usuario = usuario.Login.Trim(),
                DataHora = DateTime.Now
            });
            _db.SaveChanges();
        }

        /// <summary>Primeiro acesso: se o banco não tem usuários, cria o administrador inicial.</summary>
        public bool CriarAdminInicialSeVazio(string login, string senha)
        {
            login = (login ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(login) || login.Length > 100 ||
                string.IsNullOrWhiteSpace(senha) || senha.Length < 10 || senha.Length > 1024)
                throw new ArgumentException("Para criar o administrador inicial informe um login e uma senha com pelo menos 10 caracteres.");

            if (_db.Usuario.Any()) return false;

            var admin = new Usuario { Login = login, Role = "admin", Senha = string.Empty };
            admin.SenhaHash = _hasher.HashPassword(admin, senha);
            _db.Usuario.Add(admin);
            _db.SaveChanges();
            return true;
        }

        public Usuario CadastrarUsuario(string login, string senha, string role)
        {
            _usuarioAtual.ExigirPapel("admin", "gerente");
            login = (login ?? string.Empty).Trim();
            role = (role ?? string.Empty).Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(senha) || senha.Length < 10 || senha.Length > 1024) throw new ArgumentException("A senha deve ter pelo menos 10 caracteres.");
            if (role == "admin") _usuarioAtual.ExigirPapel("admin");

            var novo = new Usuario { Login = login, Role = role, Senha = string.Empty };
            new UsuarioValidator().ValidateAndThrow(novo);

            if (_db.Usuario.Any(u => u.Login.ToLower() == login.ToLower()))
                throw new InvalidOperationException("Já existe um usuário com esse login.");

            novo.SenhaHash = _hasher.HashPassword(novo, senha);
            _db.Usuario.Add(novo);
            _db.SaveChanges();
            return novo;
        }

        public void AtualizarUsuario(int id, string login, string role, string? novaSenha)
        {
            _usuarioAtual.ExigirPapel("admin");
            login = (login ?? string.Empty).Trim();
            role = (role ?? string.Empty).Trim().ToLowerInvariant();
            if (id <= 0) throw new ArgumentException("Informe um usuário válido.");
            if (!string.IsNullOrEmpty(novaSenha) && (novaSenha.Length < 10 || novaSenha.Length > 1024)) throw new ArgumentException("A nova senha deve ter pelo menos 10 caracteres.");
            new UsuarioValidator().ValidateAndThrow(new Usuario { Login = login, Role = role });

            var usuario = _db.Usuario.FirstOrDefault(x => x.Id == id) ?? throw new InvalidOperationException("Usuário não encontrado.");

            if (_db.Usuario.Any(x => x.Id != id && x.Login.ToLower() == login.ToLower()))
                throw new InvalidOperationException("Já existe outro usuário com esse login.");

            if (usuario.Role == "admin" && role != "admin" && _db.Usuario.Count(x => x.Role == "admin") <= 1)
                throw new InvalidOperationException("Não é possível remover o último administrador.");

            usuario.Login = login;
            usuario.Role = role;
            if (!string.IsNullOrWhiteSpace(novaSenha))
            {
                usuario.SenhaHash = _hasher.HashPassword(usuario, novaSenha);
                usuario.Senha = string.Empty;
            }

            _db.SaveChanges();
        }

        public bool ExcluirUsuario(int id)
        {
            _usuarioAtual.ExigirPapel("admin");
            var usuario = _db.Usuario.FirstOrDefault(x => x.Id == id);
            if (usuario == null) return false;

            if (string.Equals(usuario.Login, _usuarioAtual.ObterUsuario(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Você não pode excluir o próprio usuário enquanto estiver conectado.");

            if (usuario.Role == "admin" && _db.Usuario.Count(x => x.Role == "admin") <= 1)
                throw new InvalidOperationException("Não é possível excluir o último administrador.");

            _db.Usuario.Remove(usuario);
            _db.SaveChanges();
            return true;
        }

        public List<Auditoria> ListarAuditoria(int limite = 300)
        {
            _usuarioAtual.ExigirPapel("admin");
            return _db.Auditoria
                .OrderByDescending(x => x.DataHora)
                .ThenByDescending(x => x.Id)
                .Take(Math.Clamp(limite, 1, 1000))
                .Select(x => new Auditoria
                {
                    Id = x.Id,
                    Entidade = x.Entidade,
                    EntidadeId = x.EntidadeId,
                    Operacao = x.Operacao,
                    DadosAntigos = x.DadosAntigos,
                    DadosNovos = x.DadosNovos,
                    Usuario = x.Usuario,
                    DataHora = x.DataHora
                })
                .ToList();
        }
    }
}
