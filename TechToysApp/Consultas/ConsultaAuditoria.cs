using AutoMapper;
using ReaLTaiizor.Forms;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysService.Services;

namespace TechToysApp.Consultas
{
    /// <summary>Registros de auditoria (quem incluiu, alterou ou removeu cada registro).</summary>
    public partial class ConsultaAuditoria : MaterialForm
    {
        private readonly UsuarioService _usuarioService;
        private readonly IMapper _mapper;

        public ConsultaAuditoria(UsuarioService usuarioService, IMapper mapper)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
            InitializeComponent();
        }

        private void ConsultaAuditoria_Load(object sender, EventArgs e)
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
                dataGridViewConsulta.DataSource = _usuarioService.ListarAuditoria()
                    .Select(a => _mapper.Map<AuditoriaViewModel>(a))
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
