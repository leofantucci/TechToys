using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;

namespace TechToysApp.Cadastros
{
    public partial class CadastroUsuario : CadastroBase
    {
        private readonly IBaseService<Usuario> _usuarioBaseService;
        private readonly UsuarioService _usuarioService;
        private List<UsuarioViewModel> _usuarios = new();

        public CadastroUsuario(IBaseService<Usuario> usuarioBaseService, UsuarioService usuarioService)
        {
            _usuarioBaseService = usuarioBaseService;
            _usuarioService = usuarioService;
            InitializeComponent();
        }

        protected override void AplicaPermissoes()
        {
            // Gestão de usuários é exclusiva do administrador.
            var admin = UsuarioAtual.PossuiPapel("admin");
            btnNovo.Enabled = admin;
            btnEditar.Enabled = admin;
            btnExcluir.Enabled = admin;
        }

        private void PreencheTela(Usuario usuario)
        {
            txtLogin.Text = usuario.Login;
            cboRole.SelectedItem = usuario.Role;
        }

        protected override void Novo()
        {
            base.Novo();
            txtSenha.Hint = "Senha (mínimo 10 caracteres)";
        }

        protected override void Salvar()
        {
            try
            {
                var login = txtLogin.Text.Trim();
                var role = cboRole.SelectedItem?.ToString() ?? string.Empty;

                // As senhas são gravadas somente como hash pelo UsuarioService.
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    _usuarioService.AtualizarUsuario(id, login, role, string.IsNullOrEmpty(txtSenha.Text) ? null : txtSenha.Text);
                }
                else
                {
                    _usuarioService.CadastrarUsuario(login, txtSenha.Text, role);
                }

                txtSenha.Clear();
                MostrarConsulta();
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _usuarioService.ExcluirUsuario(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _usuarios = _usuarioBaseService.ReadAll<UsuarioViewModel>().OrderBy(u => u.Login).ToList();
            dataGridViewConsulta.DataSource = _usuarios;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var usuario = _usuarioBaseService.ReadById<Usuario>(id);

            txtId.Text = usuario.Id.ToString();
            txtSenha.Hint = "Nova senha (deixe em branco para manter)";
            PreencheTela(usuario);
        }
    }
}
