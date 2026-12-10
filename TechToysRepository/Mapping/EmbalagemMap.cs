using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class EmbalagemMap : IEntityTypeConfiguration<Embalagem>
    {
        public void Configure(EntityTypeBuilder<Embalagem> builder)
        {
            builder.ToTable("Embalagem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Unidade_Medida);
            builder.Property(x => x.Tipo);
            builder.Property(x => x.largura);
            builder.Property(x => x.comprimento);
            builder.Property(x => x.altura);
            builder.Property(x => x.Preco);
            builder.HasOne(x => x.Fornecedor) // relacionamento com fornecedor
                .WithMany()
                .IsRequired(false);
            builder.Navigation(x => x.Fornecedor).AutoInclude();
        }
    }
}
