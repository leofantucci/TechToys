using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroPeca : CadastroBase
    {
        private readonly IBaseService<Peca> _pecaService;
        private readonly IBaseService<Impressora> _impressoraService;
        private readonly IBaseService<MateriaPrima> _materiaPrimaService;
        private readonly EstoqueService _estoqueService;
        private List<PecaViewModel> _pecas = new();
        private List<ImpressoraViewModel> _impressoras = new();
        private List<MateriaPrimaViewModel> _materiasPrimas = new();
        private List<EstoqueViewModel> _comboMaterias = new();

        // Matérias-primas da peça: ItemId = Id da matéria-prima, Quantidade = peso em gramas.
        private List<ItemQuantidadeViewModel> _materias = new();

        public CadastroPeca(IBaseService<Peca> pecaService, IBaseService<Impressora> impressoraService,
                            IBaseService<MateriaPrima> materiaPrimaService, EstoqueService estoqueService)
        {
            _pecaService = pecaService;
            _impressoraService = impressoraService;
            _materiaPrimaService = materiaPrimaService;
            _estoqueService = estoqueService;
            InitializeComponent();

            nudPeso.ValueChanged += (_, _) => AtualizaResumo();
            nudTempo.ValueChanged += (_, _) => AtualizaResumo();
            cboImpressora.SelectedIndexChanged += (_, _) => AtualizaResumo();
        }

        private void CarregaCombos()
        {
            _impressoras = _impressoraService.ReadAll<ImpressoraViewModel>().OrderBy(i => i.Nome).ToList();
            cboImpressora.DisplayMember = nameof(ImpressoraViewModel.Descricao);
            cboImpressora.ValueMember = nameof(ImpressoraViewModel.Id);
            cboImpressora.DataSource = null;
            cboImpressora.DataSource = _impressoras;
            cboImpressora.SelectedIndex = -1;

            // Matérias-primas com o saldo atual em gramas
            _materiasPrimas = _materiaPrimaService.ReadAll<MateriaPrimaViewModel>().OrderBy(m => m.Nome).ToList();
            var saldos = _estoqueService.ObterSaldosEstoque();
            _comboMaterias = _materiasPrimas.Select(m => new EstoqueViewModel
            {
                TipoItem = nameof(MateriaPrima), Tipo = "Matéria-prima", Id = m.Id, Item = m.Nome,
                Quantidade = saldos.GetValueOrDefault((nameof(MateriaPrima), m.Id)), Unidade = "g"
            }).ToList();
            cboMateriaPrima.DisplayMember = nameof(EstoqueViewModel.Descricao);
            cboMateriaPrima.ValueMember = nameof(EstoqueViewModel.Id);
            cboMateriaPrima.DataSource = null;
            cboMateriaPrima.DataSource = _comboMaterias;
            cboMateriaPrima.SelectedIndex = -1;
        }

        #region Matérias-primas da peça
        private void btnAdicionarMateria_Click(object? sender, EventArgs e)
        {
            if (cboMateriaPrima.SelectedValue is not int idMateria)
            {
                MessageBox.Show("Selecione uma matéria-prima.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (nudPesoMateria.Value <= 0)
            {
                MessageBox.Show("Informe o peso utilizado (g).", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_materias.Any(m => m.ItemId == idMateria))
            {
                MessageBox.Show("Não selecione a mesma matéria-prima mais de uma vez.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var materia = _materiasPrimas.First(m => m.Id == idMateria);
            _materias.Add(new ItemQuantidadeViewModel
            {
                ItemId = materia.Id, Item = materia.Nome,
                Quantidade = (double)nudPesoMateria.Value, ValorUnitario = materia.PrecoGrama
            });
            cboMateriaPrima.SelectedIndex = -1;
            nudPesoMateria.Value = 0;
            AtualizaGridMaterias();
        }

        private void btnRemoverMateria_Click(object? sender, EventArgs e)
        {
            if (dataGridViewMaterias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma matéria-prima para remover.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dataGridViewMaterias.SelectedRows[0].DataBoundItem is ItemQuantidadeViewModel item)
                _materias.Remove(item);
            AtualizaGridMaterias();
        }

        private void AtualizaGridMaterias()
        {
            dataGridViewMaterias.DataSource = null;
            dataGridViewMaterias.DataSource = _materias.ToList();
            if (dataGridViewMaterias.Columns["Item"] is DataGridViewColumn item) item.HeaderText = "Matéria-prima";
            if (dataGridViewMaterias.Columns["Quantidade"] is DataGridViewColumn qtd) qtd.HeaderText = "Peso (g)";
            if (dataGridViewMaterias.Columns["ValorUnitario"] is DataGridViewColumn valor) valor.HeaderText = "Preço por g (R$)";
            if (dataGridViewMaterias.Columns["Subtotal"] is DataGridViewColumn subtotal) subtotal.HeaderText = "Custo (R$)";
            FormataGrid.Aplicar(dataGridViewMaterias);
            AtualizaResumo();
        }

        private void AtualizaResumo()
        {
            var somaPesos = _materias.Sum(m => m.Quantidade);
            var custoMaterial = _materias.Sum(m => m.Subtotal);
            var impressora = cboImpressora.SelectedItem as ImpressoraViewModel;
            var custoImpressao = impressora == null ? 0
                : new Impressora { Kwh = impressora.Kwh }.Calcular_Custo_Impressao((double)nudTempo.Value);
            lblResumo.Text = $"Soma dos pesos: {somaPesos:N3} g de {nudPeso.Value:N3} g   |   " +
                             $"Custo estimado: R$ {custoMaterial + custoImpressao:N2} (material R$ {custoMaterial:N2} + energia R$ {custoImpressao:N2})";
        }
        #endregion

        private void PreencheObjeto(Peca peca)
        {
            peca.Nome = txtNome.Text.Trim();
            peca.Impressora = cboImpressora.SelectedValue is int idImpressora
                ? _impressoraService.ReadById<Impressora>(idImpressora)
                : null;
            peca.Peso_Impressao = (double)nudPeso.Value;
            peca.Tempo_Impressao = (double)nudTempo.Value;
            peca.largura = (double)nudLargura.Value;
            peca.comprimento = (double)nudComprimento.Value;
            peca.altura = (double)nudAltura.Value;
            peca.Ativo = chkAtivo.Checked;
            peca.Unidade_Medida = "UN";

            // Sincroniza a composição: remove as que saíram, atualiza o peso e inclui as novas.
            foreach (var existente in peca.MateriasPrimas.ToList())
            {
                if (!_materias.Any(m => m.ItemId == existente.MateriaPrimaId))
                    peca.MateriasPrimas.Remove(existente);
            }
            foreach (var linha in _materias)
            {
                var existente = peca.MateriasPrimas.FirstOrDefault(x => x.MateriaPrimaId == linha.ItemId);
                if (existente != null)
                    existente.Peso = linha.Quantidade;
                else
                    peca.MateriasPrimas.Add(new PecaMateriaPrima
                    {
                        MateriaPrimaId = linha.ItemId,
                        MateriaPrima = _materiaPrimaService.ReadById<MateriaPrima>(linha.ItemId),
                        Peso = linha.Quantidade
                    });
            }

            // Campo legado mantido apontando para a primeira matéria-prima da composição.
            peca.Materia_Prima = peca.MateriasPrimas.FirstOrDefault()?.MateriaPrima;
        }

        private void PreencheTela(Peca peca)
        {
            txtNome.Text = peca.Nome;
            if (peca.Impressora != null)
                cboImpressora.SelectedValue = peca.Impressora.Id;
            nudPeso.Value = Math.Clamp((decimal)peca.Peso_Impressao, nudPeso.Minimum, nudPeso.Maximum);
            nudTempo.Value = Math.Clamp((decimal)peca.Tempo_Impressao, nudTempo.Minimum, nudTempo.Maximum);
            nudLargura.Value = Math.Clamp((decimal)peca.largura, nudLargura.Minimum, nudLargura.Maximum);
            nudComprimento.Value = Math.Clamp((decimal)peca.comprimento, nudComprimento.Minimum, nudComprimento.Maximum);
            nudAltura.Value = Math.Clamp((decimal)peca.altura, nudAltura.Minimum, nudAltura.Maximum);
            chkAtivo.Checked = peca.Ativo;

            _materias = peca.MateriasPrimas.Select(x => new ItemQuantidadeViewModel
            {
                ItemId = x.MateriaPrimaId, Item = x.MateriaPrima.Nome,
                Quantidade = x.Peso, ValorUnitario = x.MateriaPrima.Calcular_Preco_Grama()
            }).ToList();
            AtualizaGridMaterias();

            var saldo = _estoqueService.ObterQuantidadeEstoque(nameof(Peca), peca.Id);
            nudEstoqueInicial.Value = Math.Clamp(saldo, nudEstoqueInicial.Minimum, nudEstoqueInicial.Maximum);
        }

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
            _materias = new List<ItemQuantidadeViewModel>();
            AtualizaGridMaterias();
            lblEstoqueInicial.Text = "Estoque inicial (UN)";
            nudEstoqueInicial.Enabled = true;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    // A edição cadastral não movimenta estoque: saldo e histórico permanecem intactos.
                    var id = Convert.ToInt32(txtId.Text);
                    var peca = _pecaService.ReadById<Peca>(id);
                    PreencheObjeto(peca);
                    _pecaService.Update<Peca, Peca, PecaValidator>(peca);
                }
                else
                {
                    // Estoque inicial = produção: consome as matérias-primas.
                    var peca = new Peca();
                    PreencheObjeto(peca);
                    var estoqueInicial = (int)nudEstoqueInicial.Value;
                    _estoqueService.ExecutarEmTransacao(() =>
                    {
                        _pecaService.Create<Peca, Peca, PecaValidator>(peca);
                        _estoqueService.RegistrarEstoqueInicial(peca, estoqueInicial);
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
                _estoqueService.PrepararExclusao(_pecaService.ReadById<Peca>(id));
                _pecaService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _pecas = _pecaService.ReadAll<PecaViewModel>().OrderBy(p => p.Nome).ToList();
            dataGridViewConsulta.DataSource = _pecas;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaCombos();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var peca = _pecaService.ReadById<Peca>(id);

            txtId.Text = peca.Id.ToString();
            lblEstoqueInicial.Text = "Estoque atual (UN)";
            nudEstoqueInicial.Enabled = false;
            PreencheTela(peca);
        }
    }
}
