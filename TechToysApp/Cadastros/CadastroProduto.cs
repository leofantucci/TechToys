using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroProduto : CadastroBase
    {
        private readonly IBaseService<Produto> _produtoService;
        private readonly IBaseService<Peca> _pecaService;
        private readonly EstoqueService _estoqueService;
        private List<ProdutoViewModel> _produtos = new();
        private List<PecaViewModel> _pecas = new();
        private List<EstoqueViewModel> _comboPecas = new();

        // Composição: ItemId = Id da peça, Quantidade = peças por unidade do produto.
        private List<ItemQuantidadeViewModel> _composicao = new();

        public CadastroProduto(IBaseService<Produto> produtoService, IBaseService<Peca> pecaService, EstoqueService estoqueService)
        {
            _produtoService = produtoService;
            _pecaService = pecaService;
            _estoqueService = estoqueService;
            InitializeComponent();

            nudValorVenda.ValueChanged += (_, _) => AtualizaResumo();
        }

        private void CarregaComboPecas()
        {
            // Somente peças ativas podem entrar na composição, com o saldo atual.
            _pecas = _pecaService.ReadAll<PecaViewModel>().Where(p => p.Ativo).OrderBy(p => p.Nome).ToList();
            var saldos = _estoqueService.ObterSaldosEstoque();
            _comboPecas = _pecas.Select(p => new EstoqueViewModel
            {
                TipoItem = nameof(Peca), Tipo = "Peça", Id = p.Id, Item = p.Nome,
                Quantidade = saldos.GetValueOrDefault((nameof(Peca), p.Id)), Unidade = "UN"
            }).ToList();
            cboPeca.DisplayMember = nameof(EstoqueViewModel.Descricao);
            cboPeca.ValueMember = nameof(EstoqueViewModel.Id);
            cboPeca.DataSource = null;
            cboPeca.DataSource = _comboPecas;
            cboPeca.SelectedIndex = -1;
        }

        #region Composição do produto
        private void btnAdicionarPeca_Click(object? sender, EventArgs e)
        {
            if (cboPeca.SelectedValue is not int idPeca)
            {
                MessageBox.Show("Selecione uma peça.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var existente = _composicao.FirstOrDefault(c => c.ItemId == idPeca);
            if (existente != null)
            {
                existente.Quantidade += (double)nudQuantidadePeca.Value;
            }
            else
            {
                var peca = _pecas.First(p => p.Id == idPeca);
                _composicao.Add(new ItemQuantidadeViewModel
                {
                    ItemId = peca.Id, Item = peca.Nome,
                    Quantidade = (double)nudQuantidadePeca.Value, ValorUnitario = peca.CustoTotal
                });
            }
            cboPeca.SelectedIndex = -1;
            nudQuantidadePeca.Value = 1;
            AtualizaGridComposicao();
        }

        private void btnRemoverPeca_Click(object? sender, EventArgs e)
        {
            if (dataGridViewComposicao.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma peça para remover.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dataGridViewComposicao.SelectedRows[0].DataBoundItem is ItemQuantidadeViewModel item)
                _composicao.Remove(item);
            AtualizaGridComposicao();
        }

        private void AtualizaGridComposicao()
        {
            dataGridViewComposicao.DataSource = null;
            dataGridViewComposicao.DataSource = _composicao.ToList();
            if (dataGridViewComposicao.Columns["Item"] is DataGridViewColumn item) item.HeaderText = "Peça";
            if (dataGridViewComposicao.Columns["ValorUnitario"] is DataGridViewColumn valor) valor.HeaderText = "Custo da peça (R$)";
            if (dataGridViewComposicao.Columns["Subtotal"] is DataGridViewColumn subtotal) subtotal.HeaderText = "Custo (R$)";
            FormataGrid.Aplicar(dataGridViewComposicao);
            AtualizaResumo();
        }

        private void AtualizaResumo()
        {
            var custo = _composicao.Sum(c => c.Subtotal);
            var lucro = (double)nudValorVenda.Value - custo;
            lblResumo.Text = $"Custo de produção: R$ {custo:N2}   |   Lucro por unidade: R$ {lucro:N2}";
        }
        #endregion

        private void PreencheObjeto(Produto produto)
        {
            produto.Nome = txtNome.Text.Trim();
            produto.Valor_Venda = (double)nudValorVenda.Value;
            produto.Ativo = chkAtivo.Checked;
            produto.Unidade_Medida = "UN";

            // Sincroniza a composição: remove as que saíram, atualiza a quantidade e inclui as novas.
            foreach (var existente in produto.Composicao.ToList())
            {
                if (!_composicao.Any(c => c.ItemId == existente.PecaId))
                    produto.Composicao.Remove(existente);
            }
            foreach (var linha in _composicao)
            {
                var existente = produto.Composicao.FirstOrDefault(x => x.PecaId == linha.ItemId);
                if (existente != null)
                    existente.Quantidade = (int)linha.Quantidade;
                else
                    produto.Composicao.Add(new ProdutoPeca
                    {
                        PecaId = linha.ItemId,
                        Peca = _pecaService.ReadById<Peca>(linha.ItemId),
                        Quantidade = (int)linha.Quantidade
                    });
            }
        }

        private void PreencheTela(Produto produto)
        {
            txtNome.Text = produto.Nome;
            nudValorVenda.Value = Math.Clamp((decimal)produto.Valor_Venda, nudValorVenda.Minimum, nudValorVenda.Maximum);
            chkAtivo.Checked = produto.Ativo;

            _composicao = produto.Composicao.Select(x => new ItemQuantidadeViewModel
            {
                ItemId = x.PecaId, Item = x.Peca.Nome,
                Quantidade = x.Quantidade, ValorUnitario = x.Peca.Calcular_Custo_Total()
            }).ToList();
            AtualizaGridComposicao();

            var saldo = _estoqueService.ObterQuantidadeEstoque(nameof(Produto), produto.Id);
            nudEstoqueInicial.Value = Math.Clamp(saldo, nudEstoqueInicial.Minimum, nudEstoqueInicial.Maximum);
        }

        protected override void Novo()
        {
            CarregaComboPecas();
            base.Novo();
            _composicao = new List<ItemQuantidadeViewModel>();
            nudQuantidadePeca.Value = 1;
            AtualizaGridComposicao();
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
                    var produto = _produtoService.ReadById<Produto>(id);
                    PreencheObjeto(produto);
                    _produtoService.Update<Produto, Produto, ProdutoValidator>(produto);
                }
                else
                {
                    // Estoque inicial = fabricação: consome as peças da composição.
                    var produto = new Produto();
                    PreencheObjeto(produto);
                    var estoqueInicial = (int)nudEstoqueInicial.Value;
                    _estoqueService.ExecutarEmTransacao(() =>
                    {
                        _produtoService.Create<Produto, Produto, ProdutoValidator>(produto);
                        _estoqueService.RegistrarEstoqueInicial(produto, estoqueInicial);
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
                _estoqueService.PrepararExclusao(_produtoService.ReadById<Produto>(id));
                _produtoService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _produtos = _produtoService.ReadAll<ProdutoViewModel>().OrderBy(p => p.Nome).ToList();
            dataGridViewConsulta.DataSource = _produtos;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaComboPecas();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var produto = _produtoService.ReadById<Produto>(id);

            txtId.Text = produto.Id.ToString();
            lblEstoqueInicial.Text = "Estoque atual (UN)";
            nudEstoqueInicial.Enabled = false;
            PreencheTela(produto);
        }
    }
}
