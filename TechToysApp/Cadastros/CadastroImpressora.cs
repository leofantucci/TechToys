using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroImpressora : CadastroBase
    {
        private readonly IBaseService<Impressora> _impressoraService;
        private readonly EstoqueService _estoqueService;
        private List<ImpressoraViewModel> _impressoras = new();

        public CadastroImpressora(IBaseService<Impressora> impressoraService, EstoqueService estoqueService)
        {
            _impressoraService = impressoraService;
            _estoqueService = estoqueService;
            InitializeComponent();
            lblCusto.Text = $"Custo da energia: R$ {Impressora.Custo_Reais_Kwh:N3} por kWh";
        }

        private void PreencheObjeto(Impressora impressora)
        {
            impressora.Nome = txtNome.Text.Trim();
            impressora.Modelo = txtModelo.Text.Trim();
            impressora.Kwh = (double)nudKwh.Value;
        }

        private void PreencheTela(Impressora impressora)
        {
            txtNome.Text = impressora.Nome;
            txtModelo.Text = impressora.Modelo;
            nudKwh.Value = Math.Clamp((decimal)impressora.Kwh, nudKwh.Minimum, nudKwh.Maximum);
        }

        protected override void Novo()
        {
            base.Novo();
            nudKwh.Value = (decimal)new Impressora().Kwh; // padrão do domínio: 0,15 kWh
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var impressora = _impressoraService.ReadById<Impressora>(id);
                    PreencheObjeto(impressora);
                    _impressoraService.Update<Impressora, Impressora, ImpressoraValidator>(impressora);
                }
                else
                {
                    var impressora = new Impressora();
                    PreencheObjeto(impressora);
                    _impressoraService.Create<Impressora, Impressora, ImpressoraValidator>(impressora);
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
                _estoqueService.PrepararExclusao(_impressoraService.ReadById<Impressora>(id));
                _impressoraService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _impressoras = _impressoraService.ReadAll<ImpressoraViewModel>().OrderBy(i => i.Nome).ToList();
            dataGridViewConsulta.DataSource = _impressoras;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var impressora = _impressoraService.ReadById<Impressora>(id);

            txtId.Text = impressora.Id.ToString();
            PreencheTela(impressora);
        }
    }
}
