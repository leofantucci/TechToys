using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class VendaMap : IEntityTypeConfiguration<Venda>
    {
        public void Configure(EntityTypeBuilder<Venda> builder)
        {
            builder.ToTable("Venda");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Data_Hora).HasColumnType("timestamp without time zone");
            builder.HasOne(x => x.Cliente).WithMany().IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.ItensVenda).WithOne().OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(x => x.EmbalagensVenda).WithOne().OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Cliente).AutoInclude();
            builder.Navigation(x => x.ItensVenda).AutoInclude();
            builder.Navigation(x => x.EmbalagensVenda).AutoInclude();
        }
    }

    public class VendaItemMap : IEntityTypeConfiguration<VendaItem>
    {
        public void Configure(EntityTypeBuilder<VendaItem> builder)
        {
            builder.ToTable("VendaItem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade);
            builder.HasOne(x => x.Produto).WithMany()
                .HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(x => x.Produto).AutoInclude();
        }
    }

    public class VendaEmbalagemMap : IEntityTypeConfiguration<VendaEmbalagem>
    {
        public void Configure(EntityTypeBuilder<VendaEmbalagem> builder)
        {
            builder.ToTable("VendaEmbalagem");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade);
            builder.HasOne(x => x.Embalagem).WithMany()
                .HasForeignKey(x => x.EmbalagemId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(x => x.Embalagem).AutoInclude();
        }
    }
}
