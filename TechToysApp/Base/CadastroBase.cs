using System.ComponentModel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using TechToysApp.Infra;
using TechToysRepository;
using TechToysService.Services;

namespace TechToysApp.Base
{
    public partial class CadastroBase : MaterialForm
    {
        #region Declarações
        protected bool IsEditMode = false;
        #endregion

        #region Construtor
        public CadastroBase()
        {
            InitializeComponent();
        }
        #endregion

        #region Eventos de tela
        private void CadastroBase_Load(object sender, EventArgs e)
        {
            // No Designer do Visual Studio não há banco nem serviços: só desenha a tela.
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                AplicaPermissoes();
                // A tela já abre na consulta (visualizar) com todos os botões do CRUD.
                MostrarConsulta();
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Deseja realmente cancelar?", "Cancelar",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LimpaCampos();
                DescartarAlteracoes();
                MostrarConsulta();
            }
        }
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
        private void btnNovo_Click(object sender, EventArgs e)
        {
            Novo();
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsulta.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Deseja realmente excluir o registro ?", "Excluir",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var id = (int)dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value;
                    Deletar(id);
                    CarregaGrid();
                }
            }
            else
            {
                MessageBox.Show("Selecione um registro para excluir!", "Excluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            if (DesignMode) return;
            CarregaGrid();
        }

        private void dataGridViewConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (btnEditar.Enabled && btnEditar.Visible)
                Editar();
        }
        #endregion

        #region Métodos

        protected virtual void CarregaGrid()
        {
            throw new NotImplementedException();
        }

        protected virtual void Salvar()
        {
            throw new NotImplementedException();
        }
        protected virtual void Novo()
        {
            LimpaCampos();
            MostrarCadastro();
        }
        protected virtual void Editar()
        {
            if (dataGridViewConsulta.SelectedRows.Count > 0)
            {
                LimpaCampos();
                IsEditMode = true;
                var row = dataGridViewConsulta.SelectedRows[0];
                CarregarRegistro(row);
                MostrarCadastro();
            }
            else
            {
                MessageBox.Show("Selecione um registro para editar!", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        protected virtual void Deletar(int id)
        {
            throw new NotImplementedException();
        }
        protected virtual void CarregarRegistro(DataGridViewRow row)
        {
            throw new NotImplementedException();
        }

        /// <summary>Vai para a aba de consulta e recarrega a grade.</summary>
        protected void MostrarConsulta()
        {
            IsEditMode = false;
            tabControlCadastro.SelectedTab = tabPageConsulta;
            CarregaGrid();
        }

        /// <summary>Vai para a aba de cadastro (novo ou edição).</summary>
        protected void MostrarCadastro()
        {
            tabControlCadastro.SelectedTab = tabPageCadastro;
            tabControlCadastro.Focus();
        }

        /// <summary>Usuário logado no sistema.</summary>
        protected UsuarioAtualService UsuarioAtual =>
            ConfigureDI.ServiceProvider.GetRequiredService<UsuarioAtualService>();

        /// <summary>
        /// Por padrão só administrador e gerente podem incluir, editar e excluir
        /// (mesma regra do sistema web). Funcionário apenas consulta.
        /// </summary>
        protected virtual void AplicaPermissoes()
        {
            var gestor = UsuarioAtual.PossuiPapel("admin", "gerente");
            btnNovo.Enabled = gestor;
            btnEditar.Enabled = gestor;
            btnExcluir.Enabled = gestor;
        }

        /// <summary>Desfaz alterações não salvas (por exemplo, depois de um erro de validação).</summary>
        protected void DescartarAlteracoes()
        {
            ConfigureDI.ServiceProvider.GetRequiredService<EstoqueService>().DescartarAlteracoes();
        }

        /// <summary>Mostra o erro de forma amigável e descarta o que ficou pendente.</summary>
        protected void MostraErro(Exception ex)
        {
            DescartarAlteracoes();

            string mensagem = ex switch
            {
                ValidationException validacao => string.Join(Environment.NewLine,
                    validacao.Errors.Select(erro => erro.ErrorMessage).Distinct()),
                DbUpdateException banco => banco.InnerException?.Message ?? banco.Message,
                _ => ex.Message
            };
            MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected void MostraSucesso(string mensagem)
        {
            MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LimpaCampos()
        {
            IsEditMode = false;
            LimpaControles(tabPageCadastro.Controls);
        }

        private static void LimpaControles(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
                else if (control is MaterialMaskedTextBox maskedTextBox)
                    maskedTextBox.Clear();
                else if (control is ComboBox comboBox)
                    comboBox.SelectedIndex = -1;
                else if (control is NumericUpDown numeric)
                    numeric.Value = numeric.Minimum;
                else if (control is System.Windows.Forms.CheckBox checkBox)
                    checkBox.Checked = true;
                else if (control is System.Windows.Forms.GroupBox groupBox)
                    LimpaControles(groupBox.Controls);
            }
        }
        #endregion

    }
}
