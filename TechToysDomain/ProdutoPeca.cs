using TechToysDomain.Base;

namespace TechToysDomain
{
    public class ProdutoPeca : BaseEntity
    {
        public int ProdutoId { get; set; }
        public Produto Produto { get; set; } = null!;
        public int PecaId { get; set; }
        public Peca Peca { get; set; } = null!;
        public int Quantidade { get; set; }
    }
}
