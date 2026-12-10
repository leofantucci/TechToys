using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class PecaMap : IEntityTypeConfiguration<Peca>
    {
        public void Configure(EntityTypeBuilder<Peca> builder)
        {
            builder.ToTable("Peca");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Unidade_Medida);
            builder.Property(x => x.Peso_Impressao);
            builder.Property(x => x.Tempo_Impressao);
            builder.Property(x => x.largura);
            builder.Property(x => x.comprimento);
            builder.Property(x => x.altura);
            builder.Property(x => x.Ativo);
            builder.HasOne(x => x.Materia_Prima).WithMany().IsRequired(false);
            builder.HasOne(x => x.Impressora).WithMany().IsRequired(false);
            builder.HasMany(x => x.MateriasPrimas).WithOne(x => x.Peca)
                .HasForeignKey(x => x.PecaId).OnDelete(DeleteBehavior.Cascade);

            // Carrega os relacionamentos junto com a peça (usados nos cálculos de custo)
            builder.Navigation(x => x.Materia_Prima).AutoInclude();
            builder.Navigation(x => x.Impressora).AutoInclude();
            builder.Navigation(x => x.MateriasPrimas).AutoInclude();
        }
    }

    public class PecaMateriaPrimaMap : IEntityTypeConfiguration<PecaMateriaPrima>
    {
        public void Configure(EntityTypeBuilder<PecaMateriaPrima> builder)
        {
            builder.ToTable("PecaMateriaPrima");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Peso).IsRequired();
            builder.HasIndex(x => new { x.PecaId, x.MateriaPrimaId }).IsUnique();
            builder.HasOne(x => x.MateriaPrima).WithMany()
                .HasForeignKey(x => x.MateriaPrimaId).OnDelete(DeleteBehavior.Restrict);
            builder.Navigation(x => x.MateriaPrima).AutoInclude();
        }
    }
}
