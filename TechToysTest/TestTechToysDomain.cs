using System.Diagnostics;
using System.Text.Json;
using TechToysDomain;

namespace TechToysTest
{
    [TestClass]
    public sealed class TestTechToysDomain
    {
        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions { WriteIndented = true };
        }

        [TestMethod]
        public void TestFornecedor()
        {
            var fornecedor = new Fornecedor { Id = 1, Nome = "Filamentos Brasil", Email = "contato@filamentos.com" };
            var fornecedorJson = JsonSerializer.Serialize(fornecedor, OptionsJson());
            Debug.WriteLine(fornecedorJson);
            Assert.IsNotNull(fornecedorJson);
        }

        [TestMethod]
        public void TestMateriaPrimaPrecoGrama()
        {
            var materia = new MateriaPrima(1000) { Id = 1, Nome = "PLA Preto", Preco_compra = 120 };
            Assert.AreEqual(0.12, materia.Calcular_Preco_Grama(), 0.0001);
            Assert.AreEqual("g", materia.Unidade_Medida);
        }

        [TestMethod]
        public void TestPecaCustoTotal()
        {
            var impressora = new Impressora { Id = 1, Nome = "Ender", Modelo = "Ender 3", Kwh = 0.15 };
            var pla = new MateriaPrima(1000) { Id = 1, Nome = "PLA", Preco_compra = 100 };
            var peca = new Peca
            {
                Id = 1, Nome = "Engrenagem", Peso_Impressao = 50, Tempo_Impressao = 60, Impressora = impressora,
                MateriasPrimas = { new PecaMateriaPrima { MateriaPrima = pla, MateriaPrimaId = 1, Peso = 50 } }
            };

            // 50 g * R$ 0,10/g = R$ 5,00 de material; 0,15 kWh/h * 1 h * R$ 0,789 de energia
            Assert.AreEqual(5.0, peca.Calcular_Custo_Materia_Prima(), 0.0001);
            Assert.AreEqual(0.15 * Impressora.Custo_Reais_Kwh, peca.Calcular_Custo_Impressao(), 0.0001);
        }

        [TestMethod]
        public void TestEstoqueAdicionarRemover()
        {
            var estoque = new Estoque { TipoItem = nameof(Peca), ItemId = 1 };
            Assert.IsTrue(estoque.Estoque_Adicionar(10, out _));
            Assert.IsFalse(estoque.Estoque_Remover(11, out var mensagem));
            Assert.Contains("insuficiente", mensagem);
            Assert.IsTrue(estoque.Estoque_Remover(4, out _));
            Assert.AreEqual(6, estoque.Quantidade);
        }

        [TestMethod]
        public void TestVendaLucro()
        {
            var produto = new Produto { Id = 1, Nome = "Chaveiro", Valor_Venda = 20 };
            var embalagem = new Embalagem { Id = 1, Nome = "Saquinho", Preco = 1 };
            var venda = new Venda
            {
                Data_Hora = new DateTime(2026, 12, 9, 10, 0, 0),
                Cliente = new Cliente { Id = 1, Nome = "Maria" },
                ItensVenda = { new VendaItem { Produto = produto, ProdutoId = 1, Quantidade = 3 } },
                EmbalagensVenda = { new VendaEmbalagem { Embalagem = embalagem, EmbalagemId = 1, Quantidade = 3 } }
            };
            Assert.AreEqual(60, venda.Calcular_Lucro_Bruto(), 0.0001);
            Assert.AreEqual(57, venda.Calcular_Lucro_Liquido(), 0.0001);
            Debug.WriteLine(JsonSerializer.Serialize(venda.Cliente, OptionsJson()));
        }
    }
}
