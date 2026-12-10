using Microsoft.EntityFrameworkCore;
using TechToysDomain;
using TechToysRepository.Mapping;

namespace TechToysRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Fornecedor> Fornecedor { get; set; }
        public DbSet<Impressora> Impressora { get; set; }
        public DbSet<MateriaPrima> MateriaPrima { get; set; }
        public DbSet<Embalagem> Embalagem { get; set; }
        public DbSet<Peca> Peca { get; set; }
        public DbSet<PecaMateriaPrima> PecaMateriaPrima { get; set; }
        public DbSet<Produto> Produto { get; set; }
        public DbSet<ProdutoPeca> ProdutoPeca { get; set; }
        public DbSet<Venda> Venda { get; set; }
        public DbSet<VendaItem> VendaItem { get; set; }
        public DbSet<VendaEmbalagem> VendaEmbalagem { get; set; }
        public DbSet<Estoque> Estoque { get; set; }
        public DbSet<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Auditoria> Auditoria { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<Fornecedor>(new FornecedorMap().Configure);
            modelBuilder.Entity<Impressora>(new ImpressoraMap().Configure);
            modelBuilder.Entity<MateriaPrima>(new MateriaPrimaMap().Configure);
            modelBuilder.Entity<Embalagem>(new EmbalagemMap().Configure);
            modelBuilder.Entity<Peca>(new PecaMap().Configure);
            modelBuilder.Entity<PecaMateriaPrima>(new PecaMateriaPrimaMap().Configure);
            modelBuilder.Entity<Produto>(new ProdutoMap().Configure);
            modelBuilder.Entity<ProdutoPeca>(new ProdutoPecaMap().Configure);
            modelBuilder.Entity<Venda>(new VendaMap().Configure);
            modelBuilder.Entity<VendaItem>(new VendaItemMap().Configure);
            modelBuilder.Entity<VendaEmbalagem>(new VendaEmbalagemMap().Configure);
            modelBuilder.Entity<Estoque>(new EstoqueMap().Configure);
            modelBuilder.Entity<MovimentacaoEstoque>(new MovimentacaoEstoqueMap().Configure);
            modelBuilder.Entity<Usuario>(new UsuarioMap().Configure);
            modelBuilder.Entity<Auditoria>(new AuditoriaMap().Configure);
        }
    }
}
