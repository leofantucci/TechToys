using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;

namespace TechToysApp.Cadastros
{
    /// <summary>
    /// Saldo de estoque de todos os itens (consulta) e movimentação manual (cadastro).
    /// Entrada de peça = produção; entrada de produto = fabricação (regras do EstoqueService).
    /// </summary>
    public partial class CadastroEstoque : CadastroBase
    {
        // Mesma ordem dos itens do combo "Tipo do item"
        private static readonly string[] Tipos = { nameof(MateriaPrima), nameof(Embalagem), nameof(Peca), nameof(Produto) };
        private static readonly string[] NomesTipos = { "Matéria-prima", "Embalagem", "Peça", "Produto" };

        private readonly IBaseService<MateriaPrima> _materiaPrimaService;
        private readonly IBaseService<Embalagem> _embalagemService;
        private readonly IBaseService<Peca> _pecaService;
        private readonly IBaseService<Produto> _produtoService;
        private readonly EstoqueService _estoqueService;
        private List<EstoqueViewModel> _saldos = new();

        public CadastroEstoque(IBaseService<MateriaPrima> materiaPrimaService, IBaseService<Embalagem> embalagemService,
                               IBaseService<Peca> pecaService, IBaseService<Produto> produtoService, EstoqueService estoqueService)
        {
            _materiaPrimaService = materiaPrimaService;
            _embalagemService = embalagemService;
            _pecaService = pecaService;
            _produtoService = produtoService;
            _estoqueService = estoqueService;
            InitializeComponent();

            // Não há exclusão de estoque: toda alteração vira uma movimentação no histórico.
            txtId.Visible = false;
            btnExcluir.Visible = false;
            btnEditar.Text = "Movimentar";
            cboTipoItem.SelectedIndexChanged += cboTipoItem_SelectedIndexChanged;
        }

        private List<EstoqueViewModel> MontaSaldos()
        {
            var saldos = _estoqueService.ObterSaldosEstoque();
            EstoqueViewModel Linha(string tipo, int id, string nome, string unidade) => new()
            {
                TipoItem = tipo, Tipo = NomesTipos[Array.IndexOf(Tipos, tipo)], Id = id, Item = nome,
                Quantidade = saldos.GetValueOrDefault((tipo, id)), Unidade = unidade
            };

            return _materiaPrimaService.ReadAll<MateriaPrima>().Select(x => Linha(nameof(MateriaPrima), x.Id, x.Nome, x.Unidade_Medida))
                .Concat(_embalagemService.ReadAll<Embalagem>().Select(x => Linha(nameof(Embalagem), x.Id, x.Nome, x.Unidade_Medida)))
                .Concat(_pecaService.ReadAll<Peca>().Select(x => Linha(nameof(Peca), x.Id, x.Nome, x.Unidade_Medida)))
                .Concat(_produtoService.ReadAll<Produto>().Select(x => Linha(nameof(Produto), x.Id, x.Nome, x.Unidade_Medida)))
                .OrderBy(x => x.Tipo).ThenBy(x => x.Item)
                .ToList();
        }

        private void cboTipoItem_SelectedIndexChanged(object? sender, EventArgs e)
        {
            cboItem.DataSource = null;
            if (cboTipoItem.SelectedIndex < 0) return;

            var tipo = Tipos[cboTipoItem.SelectedIndex];
            cboItem.DisplayMember = nameof(EstoqueViewModel.Descricao);
            cboItem.ValueMember = nameof(EstoqueViewModel.Id);
            cboItem.DataSource = _saldos.Where(x => x.TipoItem == tipo).ToList();
            cboItem.SelectedIndex = -1;
        }

        protected override void Novo()
        {
            _saldos = MontaSaldos();
            base.Novo();
            cboOperacao.SelectedIndex = 0;
            nudQuantidade.Value = 1;
        }

        protected override void Salvar()
        {
            try
            {
                if (cboTipoItem.SelectedIndex < 0 || cboItem.SelectedValue is not int idItem)
                {
                    MessageBox.Show("Selecione o tipo e o item.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var tipo = Tipos[cboTipoItem.SelectedIndex];
                var adicionar = cboOperacao.SelectedIndex != 1;
                if (_estoqueService.AjustarEstoque(tipo, idItem, (int)nudQuantidade.Value, adicionar, out var mensagem))
                {
                    MostraSucesso(mensagem);
                    MostrarConsulta();
                }
                else
                {
                    MessageBox.Show(mensagem, "Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _saldos = MontaSaldos();
            dataGridViewConsulta.DataSource = _saldos;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            // "Movimentar" já abre com o item da linha selecionada.
            _saldos = MontaSaldos();
            if (row.DataBoundItem is not EstoqueViewModel item) return;

            cboTipoItem.SelectedIndex = Array.IndexOf(Tipos, item.TipoItem);
            cboItem.SelectedValue = item.Id;
            cboOperacao.SelectedIndex = 0;
            nudQuantidade.Value = 1;
        }
    }
}
