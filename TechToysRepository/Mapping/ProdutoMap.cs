using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("Produto");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Unidade_Medida);
            builder.Property(x => x.Peso_Impressao);
            builder.Property(x => x.Tempo_Impressao);
            builder.Property(x => x.largura);
            builder.Property(x => x.comprimento);
            builder.Property(x => x.altura);
            builder.Property(x => x.Valor_Venda);
            builder.Property(x => x.Ativo);
            builder.HasOne(x => x.Materia_Prima).WithMany().IsRequired(false);
            builder.HasOne(x => x.Impressora).WithMany().IsRequired(false);
            builder.HasMany(x => x.Composicao).WithOne(x => x.Produto)
                .HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Materia_Prima).AutoInclude();
            builder.Navigation(x => x.Impressora).AutoInclude();
            builder.Navigation(x => x.Composicao).AutoInclude();
        }
    }

    public class ProdutoPecaMap : IEntityTypeConfiguration<ProdutoPeca>
    {
        public void Configure(EntityTypeBuilder<ProdutoPeca> builder)
        {
            builder.ToTable("ProdutoPeca");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade).IsRequired();
            builder.HasIndex(x => new { x.ProdutoId, x.PecaId }).IsUnique();
            builder.HasOne(x => x.Peca).WithMany()
                .HasForeignKey(x => x.PecaId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(x => x.Peca).AutoInclude();
        }
    }
}
