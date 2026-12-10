using FluentValidation;
using TechToysDomain;
using TechToysRepository;
using TechToysRepository.Context;
using TechToysService.Validators;

namespace TechToysService.Services
{
    public class ItemQuantidadeInput
    {
        public int ItemId { get; set; }
        public int Quantidade { get; set; } = 1;
    }

    /// <summary>
    /// Fluxo transacional de vendas (portado do RepositorioTechToys do projeto web):
    /// registrar dá baixa no estoque, editar estorna e baixa de novo, cancelar devolve o estoque.
    /// </summary>
    public class VendaService
    {
        private readonly MyDBContext _db;
        private readonly EstoqueService _estoqueService;
        private readonly UsuarioAtualService _usuarioAtual;

        public VendaService(MyDBContext db, EstoqueService estoqueService, UsuarioAtualService usuarioAtual)
        {
            _db = db;
            _estoqueService = estoqueService;
            _usuarioAtual = usuarioAtual;
        }

        private (List<VendaItem> Itens, List<VendaEmbalagem> Embalagens) ProcessarItensEEmbalagens(
            List<ItemQuantidadeInput> produtosInput,
            List<ItemQuantidadeInput>? embalagensInput,
            string origemMovimento,
            int? vendaId)
        {
            if (produtosInput == null || produtosInput.Count == 0)
                throw new ArgumentException("Adicione pelo menos um produto à venda.");

            if (produtosInput.Any(p => p.ItemId <= 0 || p.Quantidade <= 0))
                throw new ArgumentException("Todos os produtos devem estar selecionados e possuir quantidade maior que zero.");

            var listaEmbalagensInput = embalagensInput ?? new List<ItemQuantidadeInput>();
            if (listaEmbalagensInput.Any(e => e.ItemId <= 0 || e.Quantidade <= 0))
                throw new ArgumentException("Todas as embalagens adicionadas devem estar selecionadas e possuir quantidade maior que zero.");

            var itensResultantes = new List<VendaItem>();
            var embalagensResultantes = new List<VendaEmbalagem>();

            // Processa produtos agrupados por ID
            foreach (var grupo in produtosInput.GroupBy(p => p.ItemId))
            {
                int totalQtd = grupo.Sum(x => x.Quantidade);
                var produto = _db.Produto.FirstOrDefault(x => x.Id == grupo.Key)
                    ?? throw new InvalidOperationException($"Produto com ID {grupo.Key} não foi encontrado.");

                if (!produto.Ativo)
                    throw new InvalidOperationException($"O produto '{produto.Nome}' está inativo.");

                var saldoProduto = _estoqueService.ObterOuCriarEstoque(produto);
                if (!saldoProduto.Estoque_Remover(totalQtd, out var erroProduto))
                    throw new InvalidOperationException($"Estoque insuficiente do produto '{produto.Nome}'. {erroProduto} Faça a fabricação do produto antes de registrar a venda.");
                _estoqueService.RegistrarMovimentacao(nameof(Produto), produto.Id, produto.Nome, "Saída", totalQtd, "UN", origemMovimento, vendaId);

                foreach (var linha in grupo)
                    itensResultantes.Add(new VendaItem { ProdutoId = produto.Id, Produto = produto, Quantidade = linha.Quantidade });
            }

            // Processa embalagens agrupadas por ID
            foreach (var grupo in listaEmbalagensInput.GroupBy(e => e.ItemId))
            {
                int totalQtd = grupo.Sum(x => x.Quantidade);
                var embalagem = _db.Embalagem.FirstOrDefault(x => x.Id == grupo.Key)
                    ?? throw new InvalidOperationException($"Embalagem com ID {grupo.Key} não foi encontrada.");

                var saldoEmbalagem = _estoqueService.ObterOuCriarEstoque(embalagem);
                if (!saldoEmbalagem.Estoque_Remover(totalQtd, out var erroEmbalagem))
                    throw new InvalidOperationException($"Estoque insuficiente da embalagem '{embalagem.Nome}'. {erroEmbalagem}");
                _estoqueService.RegistrarMovimentacao(nameof(Embalagem), embalagem.Id, embalagem.Nome, "Saída", totalQtd, "UN", origemMovimento, vendaId);

                foreach (var linha in grupo)
                    embalagensResultantes.Add(new VendaEmbalagem { EmbalagemId = embalagem.Id, Embalagem = embalagem, Quantidade = linha.Quantidade });
            }

            return (itensResultantes, embalagensResultantes);
        }

        public Venda CadastrarVendaSobDemanda(int clienteId, List<ItemQuantidadeInput> produtos, List<ItemQuantidadeInput>? embalagens, DateTime dataHora)
        {
            if (clienteId <= 0)
                throw new ArgumentException("Selecione um cliente válido.");

            Venda venda = null!;
            _estoqueService.ExecutarEmTransacao(() =>
            {
                var cliente = _db.Cliente.Find(clienteId)
                    ?? throw new InvalidOperationException($"Cliente com ID {clienteId} não foi encontrado.");

                var (itens, embalagensVenda) = ProcessarItensEEmbalagens(produtos, embalagens, "Venda", null);

                venda = new Venda
                {
                    Cliente = cliente,
                    ItensVenda = itens,
                    EmbalagensVenda = embalagensVenda,
                    Data_Hora = dataHora
                };
                new VendaValidator().ValidateAndThrow(venda);

                _db.Venda.Add(venda);
                _db.SaveChanges();

                // Agora que a venda tem Id, liga as movimentações a ela.
                foreach (var mov in _db.ChangeTracker.Entries<MovimentacaoEstoque>().Where(x => x.Entity.ReferenciaId == null && x.Entity.Origem == "Venda"))
                    mov.Entity.ReferenciaId = venda.Id;
            });
            return venda;
        }

        public void AtualizarVendaSobDemanda(int vendaId, int clienteId, List<ItemQuantidadeInput> novosProdutos, List<ItemQuantidadeInput>? novasEmbalagens, DateTime dataHora)
        {
            _usuarioAtual.ExigirPapel("admin", "gerente");
            if (vendaId <= 0 || clienteId <= 0)
                throw new ArgumentException("Confira os dados da venda.");

            _estoqueService.ExecutarEmTransacao(() =>
            {
                var venda = _db.Venda.FirstOrDefault(x => x.Id == vendaId)
                    ?? throw new InvalidOperationException("Venda não encontrada.");
                var cliente = _db.Cliente.Find(clienteId) ?? throw new InvalidOperationException("Cliente não encontrado.");

                // Estorna produtos antigos
                foreach (var itemAntigo in venda.ItensVenda)
                {
                    var prod = _db.Produto.Find(itemAntigo.ProdutoId)!;
                    _estoqueService.ObterOuCriarEstoque(prod).Estoque_Adicionar(itemAntigo.Quantidade, out _);
                    _estoqueService.RegistrarMovimentacao(nameof(Produto), prod.Id, prod.Nome, "Entrada", itemAntigo.Quantidade, "UN", "Edição de venda - estorno", vendaId);
                }

                // Estorna embalagens antigas
                foreach (var embAntiga in venda.EmbalagensVenda)
                {
                    var emb = _db.Embalagem.Find(embAntiga.EmbalagemId)!;
                    _estoqueService.ObterOuCriarEstoque(emb).Estoque_Adicionar(embAntiga.Quantidade, out _);
                    _estoqueService.RegistrarMovimentacao(nameof(Embalagem), emb.Id, emb.Nome, "Entrada", embAntiga.Quantidade, "UN", "Edição de venda - estorno", vendaId);
                }

                _db.VendaItem.RemoveRange(venda.ItensVenda);
                _db.VendaEmbalagem.RemoveRange(venda.EmbalagensVenda);
                venda.ItensVenda.Clear();
                venda.EmbalagensVenda.Clear();

                var (itens, embalagensVenda) = ProcessarItensEEmbalagens(novosProdutos, novasEmbalagens, "Edição de venda", vendaId);

                venda.Cliente = cliente;
                venda.ItensVenda = itens;
                venda.EmbalagensVenda = embalagensVenda;
                venda.Data_Hora = dataHora;
                new VendaValidator().ValidateAndThrow(venda);
            });
        }

        public bool CancelarVendaRestaurandoEstoque(int vendaId)
        {
            _usuarioAtual.ExigirPapel("admin", "gerente");
            var cancelou = false;
            _estoqueService.ExecutarEmTransacao(() =>
            {
                var venda = _db.Venda.FirstOrDefault(x => x.Id == vendaId);
                if (venda == null) return;

                foreach (var item in venda.ItensVenda)
                {
                    var produto = _db.Produto.Find(item.ProdutoId)!;
                    _estoqueService.ObterOuCriarEstoque(produto).Estoque_Adicionar(item.Quantidade, out _);
                    _estoqueService.RegistrarMovimentacao(nameof(Produto), produto.Id, produto.Nome, "Entrada", item.Quantidade, "UN", "Cancelamento de venda", vendaId);
                }

                foreach (var emb in venda.EmbalagensVenda)
                {
                    var embalagem = _db.Embalagem.Find(emb.EmbalagemId)!;
                    _estoqueService.ObterOuCriarEstoque(embalagem).Estoque_Adicionar(emb.Quantidade, out _);
                    _estoqueService.RegistrarMovimentacao(nameof(Embalagem), embalagem.Id, embalagem.Nome, "Entrada", emb.Quantidade, "UN", "Cancelamento de venda", vendaId);
                }

                _db.Venda.Remove(venda);
                cancelou = true;
            });
            return cancelou;
        }
    }
}
