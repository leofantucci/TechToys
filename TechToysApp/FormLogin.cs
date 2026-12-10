using ReaLTaiizor.Forms;
using TechToysRepository;
using TechToysService.Services;

namespace TechToysApp
{
    public partial class FormLogin : MaterialForm
    {
        private readonly UsuarioService _usuarioService;
        private readonly UsuarioAtualService _usuarioAtual;

        public FormLogin(UsuarioService usuarioService, UsuarioAtualService usuarioAtual)
        {
            _usuarioService = usuarioService;
            _usuarioAtual = usuarioAtual;
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            if (!_usuarioService.ExisteUsuario())
                lblInfo.Text = "Primeiro acesso: o login e a senha informados (mínimo 10 caracteres) " +
                               "serão cadastrados como administrador do sistema.";
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                var login = txtLogin.Text.Trim();
                var senha = txtSenha.Text;

                if (!_usuarioService.ExisteUsuario())
                    _usuarioService.CriarAdminInicialSeVazio(login, senha);

                var usuario = _usuarioService.ValidarUsuario(login, senha);
                if (usuario == null)
                {
                    MessageBox.Show("Login ou senha inválidos.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSenha.Clear();
                    return;
                }

                _usuarioAtual.Entrar(usuario);
                _usuarioService.RegistrarLogin(usuario);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
