using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroFornecedor : CadastroBase
    {
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private readonly EstoqueService _estoqueService;
        private List<FornecedorViewModel> _fornecedores = new();

        public CadastroFornecedor(IBaseService<Fornecedor> fornecedorService, EstoqueService estoqueService)
        {
            _fornecedorService = fornecedorService;
            _estoqueService = estoqueService;
            InitializeComponent();
        }

        private void PreencheObjeto(Fornecedor fornecedor)
        {
            fornecedor.Nome = txtNome.Text.Trim();
            fornecedor.Email = txtEmail.Text.Trim();
            fornecedor.Telefone = txtTelefone.Text.Trim();
            fornecedor.Site = txtSite.Text.Trim();
        }

        private void PreencheTela(Fornecedor fornecedor)
        {
            txtNome.Text = fornecedor.Nome;
            txtEmail.Text = fornecedor.Email;
            txtTelefone.Text = fornecedor.Telefone;
            txtSite.Text = fornecedor.Site;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var fornecedor = _fornecedorService.ReadById<Fornecedor>(id);
                    PreencheObjeto(fornecedor);
                    _fornecedorService.Update<Fornecedor, Fornecedor, FornecedorValidator>(fornecedor);
                }
                else
                {
                    var fornecedor = new Fornecedor();
                    PreencheObjeto(fornecedor);
                    _fornecedorService.Create<Fornecedor, Fornecedor, FornecedorValidator>(fornecedor);
                }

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
                _estoqueService.PrepararExclusao(_fornecedorService.ReadById<Fornecedor>(id));
                _fornecedorService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _fornecedores = _fornecedorService.ReadAll<FornecedorViewModel>().OrderBy(f => f.Nome).ToList();
            dataGridViewConsulta.DataSource = _fornecedores;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var fornecedor = _fornecedorService.ReadById<Fornecedor>(id);

            txtId.Text = fornecedor.Id.ToString();
            PreencheTela(fornecedor);
        }
    }
}
