using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Login).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Senha);
            builder.Property(x => x.SenhaHash);
            builder.Property(x => x.Role).IsRequired();
            builder.Property(x => x.Ativo);
            builder.Property(x => x.ExcluidoEm).HasColumnType("timestamp without time zone");
        }
    }
}
