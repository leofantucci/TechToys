using Microsoft.EntityFrameworkCore;
using TechToysDomain;
using TechToysDomain.Base;
using TechToysRepository;
using TechToysRepository.Context;

namespace TechToysService.Services
{
    /// <summary>
    /// Regras de estoque (portadas do RepositorioTechToys do projeto web):
    /// saldo por item, estoque inicial, produção de peças, fabricação de produtos,
    /// ajustes manuais, histórico de movimentações e verificação antes de excluir.
    /// </summary>
    public class EstoqueService
    {
        public static readonly string[] TiposItem = { nameof(MateriaPrima), nameof(Embalagem), nameof(Peca), nameof(Produto) };

        private readonly MyDBContext _db;
        private readonly UsuarioAtualService _usuarioAtual;

        public EstoqueService(MyDBContext db, UsuarioAtualService usuarioAtual)
        {
            _db = db;
            _usuarioAtual = usuarioAtual;
        }

        #region Transação

        /// <summary>
        /// Executa a ação inteira em uma transação. Se qualquer passo falhar, desfaz tudo
        /// no banco e descarta as alterações pendentes do contexto.
        /// </summary>
        public void ExecutarEmTransacao(Action acao)
        {
            using var transacao = _db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            try
            {
                acao();
                _db.SaveChanges();
                transacao.Commit();
            }
            catch
            {
                transacao.Rollback();
                _db.ChangeTracker.Clear();
                throw;
            }
        }

        /// <summary>Descarta alterações pendentes (por exemplo, depois de uma validação que falhou).</summary>
        public void DescartarAlteracoes()
        {
            _db.ChangeTracker.Clear();
        }

        #endregion

        #region Saldo

        internal Estoque ObterOuCriarEstoque(Item item)
        {
            var tipo = item.GetType().Name;

            // Reutiliza primeiro qualquer saldo já acompanhado pelo contexto.
            var estoqueLocal = _db.Estoque.Local.FirstOrDefault(x =>
                x.TipoItem == tipo && x.ItemId == item.Id &&
                _db.Entry(x).State != EntityState.Deleted);
            if (estoqueLocal != null) return estoqueLocal;

            var estoque = _db.Estoque.FirstOrDefault(x => x.TipoItem == tipo && x.ItemId == item.Id);
            if (estoque == null)
            {
                estoque = new Estoque { TipoItem = tipo, ItemId = item.Id, Quantidade = 0, Unidade_Medida = item.Unidade_Medida };
                _db.Estoque.Add(estoque);
            }
            return estoque;
        }

        public decimal ObterQuantidadeEstoque(string tipoItem, int itemId)
        {
            return _db.Estoque.AsNoTracking()
                .Where(x => x.TipoItem == tipoItem && x.ItemId == itemId)
                .Select(x => (decimal?)x.Quantidade).FirstOrDefault() ?? 0m;
        }

        /// <summary>Saldos de todos os itens, por tipo e id, em uma única consulta.</summary>
        public Dictionary<(string TipoItem, int ItemId), decimal> ObterSaldosEstoque()
        {
            return _db.Estoque.AsNoTracking()
                .Select(x => new { x.TipoItem, x.ItemId, x.Quantidade })
                .ToList()
                .ToDictionary(x => (x.TipoItem, x.ItemId), x => x.Quantidade);
        }

        public List<MovimentacaoEstoque> ListarMovimentacoesEstoque(int limite = 500)
        {
            return _db.MovimentacoesEstoque.AsNoTracking()
                .OrderByDescending(x => x.DataHora).ThenByDescending(x => x.Id)
                .Take(Math.Clamp(limite, 1, 5000)).ToList();
        }

        internal void RegistrarMovimentacao(string tipoItem, int itemId, string nomeItem, string operacao,
                                            decimal quantidade, string unidade, string origem, int? referenciaId = null)
        {
            _db.MovimentacoesEstoque.Add(new MovimentacaoEstoque
            {
                TipoItem = tipoItem,
                ItemId = itemId,
                NomeItem = nomeItem,
                Operacao = operacao,
                Quantidade = quantidade,
                Unidade = unidade,
                Origem = origem,
                ReferenciaId = referenciaId,
                DataHora = DateTime.Now,
                Usuario = _usuarioAtual.ObterUsuario()
            });
        }

        #endregion

        #region Estoque inicial e ajustes

        /// <summary>
        /// Registra o estoque inicial de um item recém-cadastrado.
        /// Matéria-prima e embalagem: entrada direta. Peça: produção (consome matéria-prima).
        /// Produto: fabricação (consome peças da composição).
        /// </summary>
        public void RegistrarEstoqueInicial(Item item, int quantidade)
        {
            if (quantidade < 0) throw new ArgumentOutOfRangeException(nameof(quantidade), "O estoque não pode ser negativo.");

            var saldo = ObterOuCriarEstoque(item);
            if (quantidade == 0) return;

            if (item is Peca or Produto)
            {
                if (!AjustarEstoqueInterno(item, quantidade, true, out var mensagem,
                        item is Peca ? "Estoque inicial - produção de peças" : "Estoque inicial - fabricação de produto"))
                    throw new InvalidOperationException(mensagem);
                return;
            }

            saldo.Quantidade = quantidade;
            RegistrarMovimentacao(item.GetType().Name, item.Id, item.Nome, "Entrada", quantidade, item.Unidade_Medida, "Estoque inicial");
        }

        /// <summary>Entrada ou saída de estoque. Entrada de peça/produto significa produzir/fabricar.</summary>
        public bool AjustarEstoque(string tipoItem, int id, int quantidade, bool adicionar, out string mensagem)
        {
            _usuarioAtual.ExigirPapel("admin", "gerente");
            if (id <= 0) { mensagem = "Selecione um item válido."; return false; }
            if (quantidade <= 0) { mensagem = "A quantidade deve ser maior que zero."; return false; }

            Item? item = tipoItem switch
            {
                nameof(Produto) => _db.Produto.FirstOrDefault(x => x.Id == id),
                nameof(Peca) => _db.Peca.FirstOrDefault(x => x.Id == id),
                nameof(MateriaPrima) => _db.MateriaPrima.FirstOrDefault(x => x.Id == id),
                nameof(Embalagem) => _db.Embalagem.FirstOrDefault(x => x.Id == id),
                _ => null
            };
            if (item == null) { mensagem = $"{tipoItem} com ID {id} não foi encontrado ou não permite movimentação."; return false; }

            var msg = string.Empty;
            try
            {
                ExecutarEmTransacao(() =>
                {
                    if (!AjustarEstoqueInterno(item, quantidade, adicionar, out msg))
                        throw new InvalidOperationException(msg);
                });
            }
            catch (InvalidOperationException ex)
            {
                mensagem = ex.Message;
                return false;
            }
            mensagem = msg;
            return true;
        }

        private bool AjustarEstoqueInterno(Item item, int quantidade, bool adicionar, out string mensagem, string? origem = null)
        {
            if (quantidade <= 0) { mensagem = "A quantidade deve ser maior que zero."; return false; }
            var saldo = ObterOuCriarEstoque(item);

            if (item is Peca peca && adicionar)
            {
                if (!peca.Ativo) { mensagem = $"A peça '{peca.Nome}' está inativa."; return false; }
                List<(MateriaPrima Materia, double Peso)> composicaoMaterias;
                if (peca.MateriasPrimas.Count > 0)
                    composicaoMaterias = peca.MateriasPrimas.Select(x => (Materia: x.MateriaPrima, Peso: x.Peso)).ToList();
                else if (peca.Materia_Prima != null)
                    composicaoMaterias = new List<(MateriaPrima Materia, double Peso)> { (peca.Materia_Prima, peca.Peso_Impressao) };
                else
                    composicaoMaterias = new List<(MateriaPrima Materia, double Peso)>();
                if (composicaoMaterias.Count == 0) { mensagem = $"A peça '{peca.Nome}' não possui matérias-primas vinculadas."; return false; }
                foreach (var linha in composicaoMaterias)
                {
                    var consumo = decimal.Round((decimal)linha.Peso * quantidade, 3, MidpointRounding.AwayFromZero);
                    if (consumo <= 0) { mensagem = "O peso de impressão é muito pequeno para registrar o consumo em gramas."; return false; }
                    var saldoMateria = ObterOuCriarEstoque(linha.Materia);
                    if (!saldoMateria.Estoque_Remover(consumo, out var erro))
                    { mensagem = $"Matéria-prima insuficiente ({linha.Materia.Nome}) para produzir {quantidade} unidade(s) de '{peca.Nome}'. Necessário: {consumo} g. {erro}"; return false; }
                    RegistrarMovimentacao(nameof(MateriaPrima), linha.Materia.Id, linha.Materia.Nome, "Saída", consumo, "g", "Produção de peças");
                }
                saldo.Estoque_Adicionar(quantidade, out _);
                RegistrarMovimentacao(nameof(Peca), peca.Id, peca.Nome, "Entrada", quantidade, "UN", origem ?? "Produção de peças");
                mensagem = "Peças produzidas e estoque atualizado com sucesso.";
                return true;
            }

            if (item is Produto produto && adicionar)
            {
                if (!produto.Ativo) { mensagem = $"O produto '{produto.Nome}' está inativo."; return false; }
                if (produto.Composicao.Count == 0) { mensagem = $"O produto '{produto.Nome}' não possui peças cadastradas na composição."; return false; }
                foreach (var linha in produto.Composicao)
                {
                    if (!linha.Peca.Ativo) { mensagem = $"A peça '{linha.Peca.Nome}' está inativa e não pode ser usada na fabricação."; return false; }
                    if (linha.Quantidade <= 0) { mensagem = "A composição contém uma quantidade inválida."; return false; }
                    var necessario = checked(linha.Quantidade * quantidade);
                    var saldoPeca = ObterOuCriarEstoque(linha.Peca);
                    if (!saldoPeca.Estoque_Remover(necessario, out var erro))
                    { mensagem = $"Estoque insuficiente da peça '{linha.Peca.Nome}'. Necessário: {necessario} UN. {erro}"; return false; }
                    RegistrarMovimentacao(nameof(Peca), linha.Peca.Id, linha.Peca.Nome, "Saída", necessario, "UN", "Fabricação de produto");
                }
                saldo.Estoque_Adicionar(quantidade, out _);
                RegistrarMovimentacao(nameof(Produto), produto.Id, produto.Nome, "Entrada", quantidade, "UN", origem ?? "Fabricação de produto");
                mensagem = "Produto fabricado e estoque atualizado com sucesso.";
                return true;
            }

            var sucesso = adicionar ? saldo.Estoque_Adicionar(quantidade, out mensagem) : saldo.Estoque_Remover(quantidade, out mensagem);
            if (!sucesso) return false;
            RegistrarMovimentacao(item.GetType().Name, item.Id, item.Nome, adicionar ? "Entrada" : "Saída", quantidade, saldo.Unidade_Medida, origem ?? "Ajuste manual");
            return true;
        }

        #endregion

        #region Exclusão

        /// <summary>
        /// Impede apagar cadastros que ainda têm saldo ou são usados por outros registros
        /// (o usuário recebe uma mensagem clara em vez de um erro de chave estrangeira).
        /// Se puder excluir, marca o saldo de estoque do item para remoção junto.
        /// </summary>
        public void PrepararExclusao(BaseEntity entidade)
        {
            if (entidade == null) throw new InvalidOperationException("Registro não encontrado.");

            if (entidade is Item itemEstoque && ObterQuantidadeEstoque(itemEstoque.GetType().Name, itemEstoque.Id) > 0)
                throw new InvalidOperationException("Não é possível excluir um item com estoque disponível. Faça a baixa registrada do saldo antes.");

            if (entidade is Peca peca && _db.ProdutoPeca.Any(x => x.PecaId == peca.Id))
                throw new InvalidOperationException("Não é possível excluir esta peça porque ela faz parte da composição de um ou mais produtos.");

            if (entidade is MateriaPrima materia &&
                (_db.PecaMateriaPrima.Any(x => x.MateriaPrimaId == materia.Id) ||
                 _db.Peca.Any(x => x.Materia_Prima != null && x.Materia_Prima.Id == materia.Id) ||
                 _db.Produto.Any(x => x.Materia_Prima != null && x.Materia_Prima.Id == materia.Id)))
                throw new InvalidOperationException("Não é possível excluir esta matéria-prima porque ela está vinculada a uma peça ou produto.");

            if (entidade is Impressora impressora &&
                (_db.Peca.Any(x => x.Impressora != null && x.Impressora.Id == impressora.Id) ||
                 _db.Produto.Any(x => x.Impressora != null && x.Impressora.Id == impressora.Id)))
                throw new InvalidOperationException("Não é possível excluir esta impressora porque ela está vinculada a uma peça ou produto.");

            if (entidade is Fornecedor fornecedor &&
                (_db.MateriaPrima.Any(x => x.Fornecedor != null && x.Fornecedor.Id == fornecedor.Id) ||
                 _db.Embalagem.Any(x => x.Fornecedor != null && x.Fornecedor.Id == fornecedor.Id)))
                throw new InvalidOperationException("Não é possível excluir este fornecedor porque ele está vinculado a uma matéria-prima ou embalagem.");

            if (entidade is Cliente cliente && _db.Venda.Any(x => x.Cliente.Id == cliente.Id))
                throw new InvalidOperationException("Não é possível excluir este cliente porque existem vendas vinculadas a ele.");

            if (entidade is Produto produto && _db.VendaItem.Any(x => x.ProdutoId == produto.Id))
                throw new InvalidOperationException("Não é possível excluir este produto porque ele aparece no histórico de vendas.");

            if (entidade is Embalagem embalagem && _db.VendaEmbalagem.Any(x => x.EmbalagemId == embalagem.Id))
                throw new InvalidOperationException("Não é possível excluir esta embalagem porque ela aparece no histórico de vendas.");

            if (entidade is Item item)
            {
                var tipo = item.GetType().Name;
                var registroEstoque = _db.Estoque.FirstOrDefault(x => x.TipoItem == tipo && x.ItemId == item.Id);
                if (registroEstoque != null) _db.Estoque.Remove(registroEstoque);
            }
        }

        #endregion
    }
}
