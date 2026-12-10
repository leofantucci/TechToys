using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroEmbalagem : CadastroBase
    {
        private readonly IBaseService<Embalagem> _embalagemService;
        private readonly IBaseService<Fornecedor> _fornecedorService;
        private readonly EstoqueService _estoqueService;
        private List<EmbalagemViewModel> _embalagens = new();
        private List<FornecedorViewModel> _fornecedores = new();

        public CadastroEmbalagem(IBaseService<Embalagem> embalagemService, IBaseService<Fornecedor> fornecedorService,
                                 EstoqueService estoqueService)
        {
            _embalagemService = embalagemService;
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

        private void PreencheObjeto(Embalagem embalagem)
        {
            embalagem.Nome = txtNome.Text.Trim();
            embalagem.Tipo = txtTipo.Text.Trim();
            embalagem.largura = (double)nudLargura.Value;
            embalagem.comprimento = (double)nudComprimento.Value;
            embalagem.altura = (double)nudAltura.Value;
            embalagem.Preco = (double)nudPreco.Value;
            embalagem.Unidade_Medida = "UN";
            embalagem.Fornecedor = cboFornecedor.SelectedValue is int idFornecedor
                ? _fornecedorService.ReadById<Fornecedor>(idFornecedor)
                : null;
        }

        private void PreencheTela(Embalagem embalagem)
        {
            txtNome.Text = embalagem.Nome;
            txtTipo.Text = embalagem.Tipo;
            nudLargura.Value = Math.Clamp((decimal)embalagem.largura, nudLargura.Minimum, nudLargura.Maximum);
            nudComprimento.Value = Math.Clamp((decimal)embalagem.comprimento, nudComprimento.Minimum, nudComprimento.Maximum);
            nudAltura.Value = Math.Clamp((decimal)embalagem.altura, nudAltura.Minimum, nudAltura.Maximum);
            nudPreco.Value = Math.Clamp((decimal)embalagem.Preco, nudPreco.Minimum, nudPreco.Maximum);
            if (embalagem.Fornecedor != null)
                cboFornecedor.SelectedValue = embalagem.Fornecedor.Id;

            var saldo = _estoqueService.ObterQuantidadeEstoque(nameof(Embalagem), embalagem.Id);
            nudEstoqueInicial.Value = Math.Clamp(saldo, nudEstoqueInicial.Minimum, nudEstoqueInicial.Maximum);
        }

        protected override void Novo()
        {
            CarregaComboFornecedores();
            base.Novo();
            lblEstoqueInicial.Text = "Estoque inicial (UN)";
            nudEstoqueInicial.Enabled = true;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var embalagem = _embalagemService.ReadById<Embalagem>(id);
                    PreencheObjeto(embalagem);
                    _embalagemService.Update<Embalagem, Embalagem, EmbalagemValidator>(embalagem);
                }
                else
                {
                    var embalagem = new Embalagem();
                    PreencheObjeto(embalagem);
                    var estoqueInicial = (int)nudEstoqueInicial.Value;
                    _estoqueService.ExecutarEmTransacao(() =>
                    {
                        _embalagemService.Create<Embalagem, Embalagem, EmbalagemValidator>(embalagem);
                        _estoqueService.RegistrarEstoqueInicial(embalagem, estoqueInicial);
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
                _estoqueService.PrepararExclusao(_embalagemService.ReadById<Embalagem>(id));
                _embalagemService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _embalagens = _embalagemService.ReadAll<EmbalagemViewModel>().OrderBy(e => e.Nome).ToList();
            dataGridViewConsulta.DataSource = _embalagens;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaComboFornecedores();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var embalagem = _embalagemService.ReadById<Embalagem>(id);

            txtId.Text = embalagem.Id.ToString();
            lblEstoqueInicial.Text = "Estoque atual (UN)";
            nudEstoqueInicial.Enabled = false;
            PreencheTela(embalagem);
        }
    }
}
