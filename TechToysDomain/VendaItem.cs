using TechToysDomain.Base;

namespace TechToysDomain
{
    public class VendaItem : BaseEntity
    {
        public int ProdutoId { get; set; }
        public Produto Produto { get; set; } = null!;
        public int Quantidade { get; set; }

        public double Calcular_Subtotal()
        {
            return Produto == null ? 0 : Produto.Valor_Venda * Quantidade;
        }

        public double Calcular_Custo_Producao()
        {
            return Produto == null ? 0 : Produto.Calcular_Custo_Total() * Quantidade;
        }
    }
}
