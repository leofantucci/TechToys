using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class AuditoriaMap : IEntityTypeConfiguration<Auditoria>
    {
        public void Configure(EntityTypeBuilder<Auditoria> builder)
        {
            builder.ToTable("Auditoria");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Entidade);
            builder.Property(x => x.EntidadeId);
            builder.Property(x => x.Operacao);
            builder.Property(x => x.DadosAntigos);
            builder.Property(x => x.DadosNovos);
            builder.Property(x => x.Usuario);
            builder.Property(x => x.DataHora).HasColumnType("timestamp without time zone");
        }
    }
}
