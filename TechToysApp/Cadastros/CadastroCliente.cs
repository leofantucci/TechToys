using TechToysApp.Base;
using TechToysApp.Infra;
using TechToysApp.Models;
using TechToysDomain;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysApp.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _clienteService;
        private readonly EstoqueService _estoqueService;
        private List<ClienteViewModel> _clientes = new();

        public CadastroCliente(IBaseService<Cliente> clienteService, EstoqueService estoqueService)
        {
            _clienteService = clienteService;
            _estoqueService = estoqueService;
            InitializeComponent();
            cboTipoCliente.SelectedIndexChanged += cboTipoCliente_SelectedIndexChanged;
        }

        private TipoCliente TipoSelecionado => cboTipoCliente.SelectedIndex == 1 ? TipoCliente.PJ : TipoCliente.PF;

        private void cboTipoCliente_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Cada tipo de cliente possui apenas um documento fiscal aplicável.
            txtCPF.Enabled = TipoSelecionado == TipoCliente.PF;
            txtCNPJ.Enabled = TipoSelecionado == TipoCliente.PJ;
        }

        private static string? NormalizarTexto(string? valor)
            => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

        private void PreencheObjeto(Cliente cliente)
        {
            cliente.Nome = txtNome.Text.Trim();
            cliente.TipoCliente = TipoSelecionado;
            cliente.NomeFantasia = NormalizarTexto(txtNomeFantasia.Text);
            cliente.CPF = cliente.TipoCliente == TipoCliente.PF ? NormalizarTexto(txtCPF.Text) : null;
            cliente.CNPJ = cliente.TipoCliente == TipoCliente.PJ ? NormalizarTexto(txtCNPJ.Text) : null;
            cliente.Telefone = NormalizarTexto(txtTelefone.Text);
            cliente.Email = NormalizarTexto(txtEmail.Text);
            cliente.CEP = NormalizarTexto(txtCEP.Text);
            cliente.Endereco = NormalizarTexto(txtEndereco.Text);
            cliente.Numero = NormalizarTexto(txtNumero.Text);
            cliente.Complemento = NormalizarTexto(txtComplemento.Text);
            cliente.Bairro = NormalizarTexto(txtBairro.Text);
            cliente.Cidade = NormalizarTexto(txtCidade.Text);
            cliente.Estado = NormalizarTexto(txtEstado.Text)?.ToUpperInvariant();
        }

        private void PreencheTela(Cliente cliente)
        {
            cboTipoCliente.SelectedIndex = cliente.TipoCliente == TipoCliente.PJ ? 1 : 0;
            txtNome.Text = cliente.Nome;
            txtNomeFantasia.Text = cliente.NomeFantasia ?? string.Empty;
            txtCPF.Text = cliente.CPF ?? string.Empty;
            txtCNPJ.Text = cliente.CNPJ ?? string.Empty;
            txtTelefone.Text = cliente.Telefone ?? string.Empty;
            txtEmail.Text = cliente.Email ?? string.Empty;
            txtCEP.Text = cliente.CEP ?? string.Empty;
            txtEndereco.Text = cliente.Endereco ?? string.Empty;
            txtNumero.Text = cliente.Numero ?? string.Empty;
            txtComplemento.Text = cliente.Complemento ?? string.Empty;
            txtBairro.Text = cliente.Bairro ?? string.Empty;
            txtCidade.Text = cliente.Cidade ?? string.Empty;
            txtEstado.Text = cliente.Estado ?? string.Empty;
        }

        protected override void Novo()
        {
            base.Novo();
            cboTipoCliente.SelectedIndex = 0;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var cliente = _clienteService.ReadById<Cliente>(id);
                    PreencheObjeto(cliente);
                    _clienteService.Update<Cliente, Cliente, ClienteValidator>(cliente);
                }
                else
                {
                    var cliente = new Cliente();
                    PreencheObjeto(cliente);
                    _clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);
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
                _estoqueService.PrepararExclusao(_clienteService.ReadById<Cliente>(id));
                _clienteService.Delete(id);
            }
            catch (Exception ex)
            {
                MostraErro(ex);
            }
        }

        protected override void CarregaGrid()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().OrderBy(c => c.Nome).ToList();
            dataGridViewConsulta.DataSource = _clientes;
            FormataGrid.Aplicar(dataGridViewConsulta);
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var cliente = _clienteService.ReadById<Cliente>(id);

            txtId.Text = cliente.Id.ToString();
            PreencheTela(cliente);
        }
    }
}
