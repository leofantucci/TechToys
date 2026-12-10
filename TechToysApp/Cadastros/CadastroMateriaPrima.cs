using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroMateriaPrima : CadastroBase
    {
        private readonly IBaseService<MateriaPrima> _materiaPrimaService;
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private readonly EstoqueService _estoqueService;
        private List<MateriaPrimaViewModel> _materiasPrimas = new();
        private List<FornecedorViewModel> _fornecedores = new();

        public CadastroMateriaPrima(IBaseService<MateriaPrima> materiaPrimaService, IBaseService<Fornecedor> fornecedorService,
                                    EstoqueService estoqueService)
        {
            _materiaPrimaService = materiaPrimaService;
            _fornecedorService = fornecedorService;
            _estoqueService = estoqueService;
            InitializeComponent();
        }

        private void CarregaComboFornecedores()
        {
            _fornecedores = _fornecedorService.ReadAll<FornecedorViewModel>().OrderBy(f => f.Nome).ToList();
            cboFornecedor.DisplayMember = nameof(FornecedorViewModel.Nome);
            cboFornecedor.ValueMember = nameof(FornecedorViewModel.Id);
            cboFornecedor.DataSource = null;
            cboFornecedor.DataSource = _fornecedores;
            cboFornecedor.SelectedIndex = -1;
        }

        private void PreencheObjeto(MateriaPrima materiaPrima)
        {
            materiaPrima.Nome = txtNome.Text.Trim();
            materiaPrima.Peso_compra = (int)nudPesoCompra.Value;
            materiaPrima.Preco_compra = (double)nudPrecoCompra.Value;
            materiaPrima.Unidade_Medida = "g";
            materiaPrima.Fornecedor = cboFornecedor.SelectedValue is int idFornecedor
                ? _fornecedorService.ReadById<Fornecedor>(idFornecedor)
                : null;
        }

        private void PreencheTela(MateriaPrima materiaPrima)
        {
            txtNome.Text = materiaPrima.Nome;
            nudPesoCompra.Value = Math.Clamp(materiaPrima.Peso_compra, nudPesoCompra.Minimum, nudPesoCompra.Maximum);
            nudPrecoCompra.Value = Math.Clamp((decimal)materiaPrima.Preco_compra, nudPrecoCompra.Minimum, nudPrecoCompra.Maximum);
            cboFornecedor.SelectedValue = materiaPrima.Fornecedor?.Id ?? 0;

            // Na edição o estoque só é alterado pela tela de Estoque (fica registrado no histórico).
            var saldo = _estoqueService.ObterQuantidadeEstoque(nameof(MateriaPrima), materiaPrima.Id);
            nudEstoqueInicial.Value = Math.Clamp(saldo, nudEstoqueInicial.Minimum, nudEstoqueInicial.Maximum);
        }

        protected override void Novo()
        {
            CarregaComboFornecedores();
            base.Novo();
            lblEstoqueInicial.Text = "Estoque inicial (g)";
            nudEstoqueInicial.Enabled = true;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var materiaPrima = _materiaPrimaService.ReadById<MateriaPrima>(id);
                    PreencheObjeto(materiaPrima);
                    _materiaPrimaService.Update<MateriaPrima, MateriaPrima, MateriaPrimaValidator>(materiaPrima);
                }
                else
                {
                    var materiaPrima = new MateriaPrima();
                    PreencheObjeto(materiaPrima);
                    var estoqueInicial = (int)nudEstoqueInicial.Value;
                    _estoqueService.ExecutarEmTransacao(() =>
                    {
                        _materiaPrimaService.Create<MateriaPrima, MateriaPrima, MateriaPrimaValidator>(materiaPrima);
                        _estoqueService.RegistrarEstoqueInicial(materiaPrima, estoqueInicial);
                    });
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
                _estoqueService.PrepararExclusao(_materiaPrimaService.ReadById<MateriaPrima>(id));
                _materiaPrimaService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _materiasPrimas = _materiaPrimaService.ReadAll<MateriaPrimaViewModel>().OrderBy(m => m.Nome).ToList();
            dataGridViewConsulta.DataSource = _materiasPrimas;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaComboFornecedores();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var materiaPrima = _materiaPrimaService.ReadById<MateriaPrima>(id);

            txtId.Text = materiaPrima.Id.ToString();
            lblEstoqueInicial.Text = "Estoque atual (g)";
            nudEstoqueInicial.Enabled = false;
            PreencheTela(materiaPrima);
        }
    }
}
