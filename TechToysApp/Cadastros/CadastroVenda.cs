using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;

namespace TechToysApp.Cadastros
{
    public partial class CadastroVenda : CadastroBase
    {
        private readonly IBaseService<Venda> _vendaBaseService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<Produto> _produtoService;
        private readonly IBaseService<Embalagem> _embalagemService;
        private readonly VendaService _vendaService;
        private readonly EstoqueService _estoqueService;
        private List<VendaViewModel> _vendas = new();
        private List<ClienteViewModel> _clientes = new();
        private List<ProdutoViewModel> _produtosCadastrados = new();
        private List<EmbalagemViewModel> _embalagensCadastradas = new();

        // Itens da venda: ItemId = Id do produto/embalagem.
        private List<ItemQuantidadeViewModel> _produtos = new();
        private List<ItemQuantidadeViewModel> _embalagens = new();

        public CadastroVenda(IBaseService<Venda> vendaBaseService, IBaseService<Cliente> clienteService,
                             IBaseService<Produto> produtoService, IBaseService<Embalagem> embalagemService,
                             VendaService vendaService, EstoqueService estoqueService)
        {
            _vendaBaseService = vendaBaseService;
            _clienteService = clienteService;
            _produtoService = produtoService;
            _embalagemService = embalagemService;
            _vendaService = vendaService;
            _estoqueService = estoqueService;
            InitializeComponent();
        }

        protected override void AplicaPermissoes()
        {
            base.AplicaPermissoes();
            // Qualquer usuário pode registrar vendas; editar e cancelar é só para admin/gerente.
            btnNovo.Enabled = true;
        }

        private void CarregaCombos()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().OrderBy(c => c.Nome).ToList();
            cboCliente.DisplayMember = nameof(ClienteViewModel.Nome);
            cboCliente.ValueMember = nameof(ClienteViewModel.Id);
            cboCliente.DataSource = null;
            cboCliente.DataSource = _clientes;
            cboCliente.SelectedIndex = -1;

            var saldos = _estoqueService.ObterSaldosEstoque();

            _produtosCadastrados = _produtoService.ReadAll<ProdutoViewModel>().Where(p => p.Ativo).OrderBy(p => p.Nome).ToList();
            cboProduto.DisplayMember = nameof(EstoqueViewModel.Descricao);
            cboProduto.ValueMember = nameof(EstoqueViewModel.Id);
            cboProduto.DataSource = null;
            cboProduto.DataSource = _produtosCadastrados.Select(p => new EstoqueViewModel
            {
                TipoItem = nameof(Produto), Tipo = "Produto", Id = p.Id, Item = p.Nome,
                Quantidade = saldos.GetValueOrDefault((nameof(Produto), p.Id)), Unidade = "UN"
            }).ToList();
            cboProduto.SelectedIndex = -1;

            _embalagensCadastradas = _embalagemService.ReadAll<EmbalagemViewModel>().OrderBy(e => e.Nome).ToList();
            cboEmbalagem.DisplayMember = nameof(EstoqueViewModel.Descricao);
            cboEmbalagem.ValueMember = nameof(EstoqueViewModel.Id);
            cboEmbalagem.DataSource = null;
            cboEmbalagem.DataSource = _embalagensCadastradas.Select(e => new EstoqueViewModel
            {
                TipoItem = nameof(Embalagem), Tipo = "Embalagem", Id = e.Id, Item = e.Nome,
                Quantidade = saldos.GetValueOrDefault((nameof(Embalagem), e.Id)), Unidade = "UN"
            }).ToList();
            cboEmbalagem.SelectedIndex = -1;
        }

        #region Itens da venda
        private static void AdicionaItem(List<ItemQuantidadeViewModel> lista, int id, string nome, double quantidade, double valorUnitario)
        {
            var existente = lista.FirstOrDefault(x => x.ItemId == id);
            if (existente != null)
                existente.Quantidade += quantidade;
            else
                lista.Add(new ItemQuantidadeViewModel { ItemId = id, Item = nome, Quantidade = quantidade, ValorUnitario = valorUnitario });
        }

        private void btnAdicionarProduto_Click(object? sender, EventArgs e)
        {
            if (cboProduto.SelectedValue is not int idProduto)
            {
                MessageBox.Show("Selecione um produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var produto = _produtosCadastrados.First(p => p.Id == idProduto);
            AdicionaItem(_produtos, produto.Id, produto.Nome, (double)nudQuantidadeProduto.Value, produto.Valor_Venda);
            cboProduto.SelectedIndex = -1;
            nudQuantidadeProduto.Value = 1;
            AtualizaGrids();
        }

        private void btnRemoverProduto_Click(object? sender, EventArgs e)
        {
            RemoveSelecionado(dataGridViewProdutos, _produtos, "produto");
        }

        private void btnAdicionarEmbalagem_Click(object? sender, EventArgs e)
        {
            if (cboEmbalagem.SelectedValue is not int idEmbalagem)
            {
                MessageBox.Show("Selecione uma embalagem.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var embalagem = _embalagensCadastradas.First(x => x.Id == idEmbalagem);
            AdicionaItem(_embalagens, embalagem.Id, embalagem.Nome, (double)nudQuantidadeEmbalagem.Value, embalagem.Preco);
            cboEmbalagem.SelectedIndex = -1;
            nudQuantidadeEmbalagem.Value = 1;
            AtualizaGrids();
        }

        private void btnRemoverEmbalagem_Click(object? sender, EventArgs e)
        {
            RemoveSelecionado(dataGridViewEmbalagens, _embalagens, "embalagem");
        }

        private void RemoveSelecionado(DataGridView grid, List<ItemQuantidadeViewModel> lista, string nome)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show($"Selecione um(a) {nome} para remover.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (grid.SelectedRows[0].DataBoundItem is ItemQuantidadeViewModel item)
                lista.Remove(item);
            AtualizaGrids();
        }

        private void AtualizaGrids()
        {
            dataGridViewProdutos.DataSource = null;
            dataGridViewProdutos.DataSource = _produtos.ToList();
            if (dataGridViewProdutos.Columns["Item"] is DataGridViewColumn produto) produto.HeaderText = "Produto";
            FormataGrid.Aplicar(dataGridViewProdutos);

            dataGridViewEmbalagens.DataSource = null;
            dataGridViewEmbalagens.DataSource = _embalagens.ToList();
            if (dataGridViewEmbalagens.Columns["Item"] is DataGridViewColumn embalagem) embalagem.HeaderText = "Embalagem";
            if (dataGridViewEmbalagens.Columns["ValorUnitario"] is DataGridViewColumn custo) custo.HeaderText = "Custo unitário (R$)";
            FormataGrid.Aplicar(dataGridViewEmbalagens);

            var total = _produtos.Sum(p => p.Subtotal);
            var custoEmbalagens = _embalagens.Sum(e => e.Subtotal);
            lblResumo.Text = $"Total da venda: R$ {total:N2}   |   Custo das embalagens: R$ {custoEmbalagens:N2}";
        }
        #endregion

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
            _produtos = new List<ItemQuantidadeViewModel>();
            _embalagens = new List<ItemQuantidadeViewModel>();
            dtpData.Value = DateTime.Today;
            dtpHora.Value = DateTime.Now;
            nudQuantidadeProduto.Value = 1;
            nudQuantidadeEmbalagem.Value = 1;
            AtualizaGrids();
        }

        private void PreencheTela(Venda venda)
        {
            cboCliente.SelectedValue = venda.Cliente.Id;
            dtpData.Value = venda.Data_Hora.Date;
            dtpHora.Value = DateTime.Today.Add(venda.Data_Hora.TimeOfDay);
            _produtos = venda.ItensVenda.Select(i => new ItemQuantidadeViewModel
            {
                ItemId = i.ProdutoId, Item = i.Produto.Nome, Quantidade = i.Quantidade, ValorUnitario = i.Produto.Valor_Venda
            }).ToList();
            _embalagens = venda.EmbalagensVenda.Select(e => new ItemQuantidadeViewModel
            {
                ItemId = e.EmbalagemId, Item = e.Embalagem.Nome, Quantidade = e.Quantidade, ValorUnitario = e.Embalagem.Preco
            }).ToList();
            AtualizaGrids();
        }

        protected override void Salvar()
        {
            try
            {
                var clienteId = cboCliente.SelectedValue is int id ? id : 0;
                var dataHora = dtpData.Value.Date + dtpHora.Value.TimeOfDay;
                var produtos = _produtos.Select(p => new ItemQuantidadeInput { ItemId = p.ItemId, Quantidade = (int)p.Quantidade }).ToList();
                var embalagens = _embalagens.Select(e => new ItemQuantidadeInput { ItemId = e.ItemId, Quantidade = (int)e.Quantidade }).ToList();

                // O VendaService valida, dá baixa no estoque e registra as movimentações.
                if (IsEditMode)
                    _vendaService.AtualizarVendaSobDemanda(Convert.ToInt32(txtId.Text), clienteId, produtos, embalagens, dataHora);
                else
                    _vendaService.CadastrarVendaSobDemanda(clienteId, produtos, embalagens, dataHora);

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
                // Excluir uma venda = cancelar, devolvendo os produtos e embalagens ao estoque.
                _vendaService.CancelarVendaRestaurandoEstoque(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _vendas = _vendaBaseService.ReadAll<VendaViewModel>().OrderByDescending(v => v.Data_Hora).ToList();
            dataGridViewConsulta.DataSource = _vendas;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaCombos();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var venda = _vendaBaseService.ReadById<Venda>(id);

            txtId.Text = venda.Id.ToString();
            PreencheTela(venda);
        }
    }
}
