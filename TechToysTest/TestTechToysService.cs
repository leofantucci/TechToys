using System.Text.Json;
using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TechToysDomain;
using TechToysRepository;
using TechToysRepository.Base;
using TechToysRepository.Context;
using TechToysService.Base;
using TechToysService.Services;
using TechToysService.Validators;

namespace TechToysTest
{
    [TestClass]
    public class TestTechToysService
    {
        // Banco separado só para os testes, para não misturar com os dados do sistema (TechToysDB).
        private const string ConStr = "Host=localhost;Port=5432;Database=TechToysTestDB;Username=postgres;Password=ifsp";

        private ServiceCollection services;

        [ClassInitialize]
        public static void RecriarBanco(TestContext context)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var options = new DbContextOptionsBuilder<MyDBContext>().UseNpgsql(ConStr).Options;
            using var db = new MyDBContext(options); // o construtor já chama EnsureCreated
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }

        public ServiceProvider ConfigureServices()
        {
            services = new ServiceCollection();
            services.AddSingleton<UsuarioAtualService>();
            services.AddDbContext<MyDBContext>((sp, options) => options.UseNpgsql(ConStr)
                .AddInterceptors(new AuditoriaInterceptor(sp.GetRequiredService<UsuarioAtualService>())));

            services.AddScoped<IBaseRepository<Fornecedor>, BaseRepository<Fornecedor>>();
            services.AddScoped<IBaseRepository<Impressora>, BaseRepository<Impressora>>();
            services.AddScoped<IBaseRepository<MateriaPrima>, BaseRepository<MateriaPrima>>();
            services.AddScoped<IBaseRepository<Peca>, BaseRepository<Peca>>();
            services.AddScoped<IBaseRepository<Produto>, BaseRepository<Produto>>();
            services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            services.AddScoped<IBaseRepository<Venda>, BaseRepository<Venda>>();

            services.AddScoped<IBaseService<Fornecedor>, BaseService<Fornecedor>>();
            services.AddScoped<IBaseService<Impressora>, BaseService<Impressora>>();
            services.AddScoped<IBaseService<MateriaPrima>, BaseService<MateriaPrima>>();
            services.AddScoped<IBaseService<Peca>, BaseService<Peca>>();
            services.AddScoped<IBaseService<Produto>, BaseService<Produto>>();
            services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            services.AddScoped<IBaseService<Venda>, BaseService<Venda>>();

            services.AddScoped<EstoqueService>();
            services.AddScoped<VendaService>();
            services.AddScoped<UsuarioService>();

            services.AddSingleton(new MapperConfiguration(cfg => { }, NullLoggerFactory.Instance).CreateMapper());

            var provider = services.BuildServiceProvider();
            // Os testes rodam como administrador.
            provider.GetRequiredService<UsuarioAtualService>().Entrar(new Usuario { Id = 1, Login = "teste", Role = "admin" });
            return provider;
        }

        [TestMethod]
        public void TestFornecedorService()
        {
            var serviceProvider = ConfigureServices();
            var fornecedorService = serviceProvider.GetService<IBaseService<Fornecedor>>()!;
            var fornecedor = new Fornecedor { Nome = "Filamentos Brasil", Email = "contato@filamentos.com" };
            var result = fornecedorService.Create<Fornecedor, Fornecedor, FornecedorValidator>(fornecedor);
            Console.WriteLine(JsonSerializer.Serialize(result));
            Assert.IsGreaterThan(0, result.Id);

            // Update do BaseService (mapeia a entidade para ela mesma)
            result.Telefone = "(11) 99999-0000";
            fornecedorService.Update<Fornecedor, Fornecedor, FornecedorValidator>(result);
            Assert.AreEqual("(11) 99999-0000", fornecedorService.ReadById<Fornecedor>(result.Id).Telefone);
        }

        [TestMethod]
        public void TestFornecedorValidator()
        {
            var serviceProvider = ConfigureServices();
            var fornecedorService = serviceProvider.GetService<IBaseService<Fornecedor>>()!;
            Assert.ThrowsExactly<ValidationException>(() =>
                fornecedorService.Create<Fornecedor, Fornecedor, FornecedorValidator>(new Fornecedor { Nome = "" }));
        }

        [TestMethod]
        public void TestFluxoProducaoEVenda()
        {
            var sp = ConfigureServices();
            var fornecedorService = sp.GetRequiredService<IBaseService<Fornecedor>>();
            var impressoraService = sp.GetRequiredService<IBaseService<Impressora>>();
            var materiaService = sp.GetRequiredService<IBaseService<MateriaPrima>>();
            var pecaService = sp.GetRequiredService<IBaseService<Peca>>();
            var produtoService = sp.GetRequiredService<IBaseService<Produto>>();
            var clienteService = sp.GetRequiredService<IBaseService<Cliente>>();
            var estoque = sp.GetRequiredService<EstoqueService>();
            var vendas = sp.GetRequiredService<VendaService>();

            var fornecedor = fornecedorService.Create<Fornecedor, Fornecedor, FornecedorValidator>(new Fornecedor { Nome = "Fornecedor PLA" });
            var impressora = impressoraService.Create<Impressora, Impressora, ImpressoraValidator>(new Impressora { Nome = "Ender", Modelo = "Ender 3 V2", Kwh = 0.15 });

            // Matéria-prima com 1000 g de estoque inicial
            var pla = new MateriaPrima(1000) { Nome = "PLA Preto", Preco_compra = 120, Fornecedor = fornecedor };
            estoque.ExecutarEmTransacao(() =>
            {
                materiaService.Create<MateriaPrima, MateriaPrima, MateriaPrimaValidator>(pla);
                estoque.RegistrarEstoqueInicial(pla, 1000);
            });
            Assert.AreEqual(1000m, estoque.ObterQuantidadeEstoque(nameof(MateriaPrima), pla.Id));

            // Peça de 50 g, produzindo 4 unidades no cadastro (consome 200 g)
            var peca = new Peca
            {
                Nome = "Engrenagem", Impressora = impressora, Materia_Prima = pla,
                Peso_Impressao = 50, Tempo_Impressao = 60, largura = 10, comprimento = 10, altura = 5,
                MateriasPrimas = { new PecaMateriaPrima { MateriaPrimaId = pla.Id, MateriaPrima = pla, Peso = 50 } }
            };
            estoque.ExecutarEmTransacao(() =>
            {
                pecaService.Create<Peca, Peca, PecaValidator>(peca);
                estoque.RegistrarEstoqueInicial(peca, 4);
            });
            Assert.AreEqual(800m, estoque.ObterQuantidadeEstoque(nameof(MateriaPrima), pla.Id));
            Assert.AreEqual(4m, estoque.ObterQuantidadeEstoque(nameof(Peca), peca.Id));

            // Produto com 2 peças, fabricando 1 no cadastro
            var produto = new Produto
            {
                Nome = "Kit Engrenagens", Valor_Venda = 30,
                Composicao = { new ProdutoPeca { PecaId = peca.Id, Peca = peca, Quantidade = 2 } }
            };
            estoque.ExecutarEmTransacao(() =>
            {
                produtoService.Create<Produto, Produto, ProdutoValidator>(produto);
                estoque.RegistrarEstoqueInicial(produto, 1);
            });
            Assert.AreEqual(2m, estoque.ObterQuantidadeEstoque(nameof(Peca), peca.Id));
            Assert.AreEqual(1m, estoque.ObterQuantidadeEstoque(nameof(Produto), produto.Id));

            // Produção manual de mais 2 peças (consome mais 100 g)
            Assert.IsTrue(estoque.AjustarEstoque(nameof(Peca), peca.Id, 2, true, out var msg), msg);
            Assert.AreEqual(700m, estoque.ObterQuantidadeEstoque(nameof(MateriaPrima), pla.Id));

            // Venda baixa o estoque do produto
            var cliente = clienteService.Create<Cliente, Cliente, ClienteValidator>(new Cliente { Nome = "Maria", TipoCliente = TipoCliente.PF, CPF = "123.456.789-00" });
            var venda = vendas.CadastrarVendaSobDemanda(cliente.Id,
                new List<ItemQuantidadeInput> { new() { ItemId = produto.Id, Quantidade = 1 } }, null, DateTime.Now);
            Assert.AreEqual(0m, estoque.ObterQuantidadeEstoque(nameof(Produto), produto.Id));

            // Sem estoque: a segunda venda é recusada e nada é gravado
            Assert.ThrowsExactly<InvalidOperationException>(() => vendas.CadastrarVendaSobDemanda(cliente.Id,
                new List<ItemQuantidadeInput> { new() { ItemId = produto.Id, Quantidade = 1 } }, null, DateTime.Now));
            Assert.AreEqual(0m, estoque.ObterQuantidadeEstoque(nameof(Produto), produto.Id));

            // Não deixa excluir matéria-prima usada por peça nem cliente com venda
            Assert.ThrowsExactly<InvalidOperationException>(() => estoque.PrepararExclusao(materiaService.ReadById<MateriaPrima>(pla.Id)));
            Assert.ThrowsExactly<InvalidOperationException>(() => estoque.PrepararExclusao(clienteService.ReadById<Cliente>(cliente.Id)));

            // Cancelar a venda devolve o estoque
            Assert.IsTrue(vendas.CancelarVendaRestaurandoEstoque(venda.Id));
            Assert.AreEqual(1m, estoque.ObterQuantidadeEstoque(nameof(Produto), produto.Id));

            // Edição da peça pelo BaseService (troca o peso total e da matéria-prima)
            var pecaEditada = pecaService.ReadById<Peca>(peca.Id);
            pecaEditada.Peso_Impressao = 60;
            pecaEditada.MateriasPrimas[0].Peso = 60;
            pecaService.Update<Peca, Peca, PecaValidator>(pecaEditada);
            Assert.AreEqual(60, pecaService.ReadById<Peca>(peca.Id).MateriasPrimas.Single().Peso);

            Assert.IsGreaterThan(0, estoque.ListarMovimentacoesEstoque().Count);
            var auditoria = sp.GetRequiredService<UsuarioService>().ListarAuditoria();
            Assert.IsGreaterThan(0, auditoria.Count);
            Assert.IsTrue(auditoria.All(a => a.EntidadeId > 0), "A auditoria deve guardar o Id real do registro.");
        }

        [TestMethod]
        public void TestTrocarMateriaPrimaDaPeca()
        {
            var sp = ConfigureServices();
            var fornecedorService = sp.GetRequiredService<IBaseService<Fornecedor>>();
            var impressoraService = sp.GetRequiredService<IBaseService<Impressora>>();
            var materiaService = sp.GetRequiredService<IBaseService<MateriaPrima>>();
            var pecaService = sp.GetRequiredService<IBaseService<Peca>>();

            var fornecedor = fornecedorService.Create<Fornecedor, Fornecedor, FornecedorValidator>(new Fornecedor { Nome = "Fornecedor Cores" });
            var impressora = impressoraService.Create<Impressora, Impressora, ImpressoraValidator>(new Impressora { Nome = "Bambu", Modelo = "A1", Kwh = 0.1 });
            var azul = materiaService.Create<MateriaPrima, MateriaPrima, MateriaPrimaValidator>(new MateriaPrima(1000) { Nome = "PLA Azul", Preco_compra = 100, Fornecedor = fornecedor });
            var verde = materiaService.Create<MateriaPrima, MateriaPrima, MateriaPrimaValidator>(new MateriaPrima(1000) { Nome = "PLA Verde", Preco_compra = 100, Fornecedor = fornecedor });

            var peca = pecaService.Create<Peca, Peca, PecaValidator>(new Peca
            {
                Nome = "Botão", Impressora = impressora, Materia_Prima = azul,
                Peso_Impressao = 10, Tempo_Impressao = 15, largura = 2, comprimento = 2, altura = 1,
                MateriasPrimas = { new PecaMateriaPrima { MateriaPrimaId = azul.Id, MateriaPrima = azul, Peso = 10 } }
            });

            // Mesmo fluxo da tela: remove a linha do azul e inclui o verde
            var editada = pecaService.ReadById<Peca>(peca.Id);
            editada.MateriasPrimas.Remove(editada.MateriasPrimas.Single());
            editada.MateriasPrimas.Add(new PecaMateriaPrima { MateriaPrimaId = verde.Id, MateriaPrima = verde, Peso = 10 });
            editada.Materia_Prima = verde;
            pecaService.Update<Peca, Peca, PecaValidator>(editada);

            var options = new DbContextOptionsBuilder<MyDBContext>().UseNpgsql(ConStr).Options;
            using var outroContexto = new MyDBContext(options); // lê direto do banco
            var linhas = outroContexto.PecaMateriaPrima.Where(x => x.PecaId == peca.Id).ToList();
            Assert.HasCount(1, linhas);
            Assert.AreEqual(verde.Id, linhas[0].MateriaPrimaId);
        }

        [TestMethod]
        public void TestUsuarioLogin()
        {
            var sp = ConfigureServices();
            var usuarios = sp.GetRequiredService<UsuarioService>();
            usuarios.CriarAdminInicialSeVazio("admin", "senha-forte-123");

            Assert.IsNotNull(usuarios.ValidarUsuario("admin", "senha-forte-123"));
            Assert.IsNull(usuarios.ValidarUsuario("admin", "senha-errada"));

            var gerente = usuarios.CadastrarUsuario("gerente1", "outra-senha-123", "gerente");
            Assert.IsNotNull(usuarios.ValidarUsuario("GERENTE1", "outra-senha-123"));
            Assert.IsTrue(usuarios.ExcluirUsuario(gerente.Id));
        }
    }
}
