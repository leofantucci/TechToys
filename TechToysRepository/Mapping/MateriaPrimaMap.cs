using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class MateriaPrimaMap : IEntityTypeConfiguration<MateriaPrima>
    {
        public void Configure(EntityTypeBuilder<MateriaPrima> builder)
        {
            builder.ToTable("MateriaPrima");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Unidade_Medida);
            builder.Property(x => x.Peso_compra);
            builder.Property(x => x.Preco_compra);
            builder.HasOne(x => x.Fornecedor) // relacionamento com fornecedor
                .WithMany()
                .IsRequired(false);
            builder.Navigation(x => x.Fornecedor).AutoInclude();
        }
    }
}
