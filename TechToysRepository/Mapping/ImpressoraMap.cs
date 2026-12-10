using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class ImpressoraMap : IEntityTypeConfiguration<Impressora>
    {
        public void Configure(EntityTypeBuilder<Impressora> builder)
        {
            builder.ToTable("Impressora");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Modelo).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Kwh);
        }
    }
}
