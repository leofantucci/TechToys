using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;
using TechToysApp.Cadastros;
using TechToysApp.Consultas;
using TechToysApp.Infra;
using TechToysRepository;

namespace TechToysApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            var usuario = ConfigureDI.ServiceProvider.GetRequiredService<UsuarioAtualService>();
            Text = $"Infinity Soluções - Gestão  |  Usuário: {usuario.Login} ({usuario.Role})";

            // Usuários e auditoria são exclusivos do administrador (igual ao sistema web).
            administracaoToolStripMenuItem.Visible = usuario.PossuiPapel("admin");
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider!.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFornecedor>();
        }

        private void impressorasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroImpressora>();
        }

        private void materiasPrimasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroMateriaPrima>();
        }

        private void embalagensToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEmbalagem>();
        }

        private void pecasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroPeca>();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroProduto>();
        }

        private void saldoEstoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEstoque>();
        }

        private void historicoEstoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<ConsultaMovimentacoes>();
        }

        private void vendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroVenda>();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroUsuario>();
        }

        private void auditoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<ConsultaAuditoria>();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
