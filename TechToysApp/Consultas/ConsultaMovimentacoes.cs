using AutoMapper;
using ReaLTaiizor.Forms;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysService.Services;

namespace TechToysApp.Consultas
{
    /// <summary>Histórico permanente de entradas e saídas de estoque.</summary>
    public partial class ConsultaMovimentacoes : MaterialForm
    {
        private readonly EstoqueService _estoqueService;
        private readonly IMapper _mapper;

        public ConsultaMovimentacoes(EstoqueService estoqueService, IMapper mapper)
        {
            _estoqueService = estoqueService;
            _mapper = mapper;
            InitializeComponent();
        }

        private void ConsultaMovimentacoes_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            CarregaGrid();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregaGrid();
        }

        private void CarregaGrid()
        {
            try
            {
                dataGridViewConsulta.DataSource = _estoqueService.ListarMovimentacoesEstoque()
                    .Select(m => _mapper.Map<MovimentacaoEstoqueViewModel>(m))
                    .ToList();
                FormataGrid.Aplicar(dataGridViewConsulta);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
