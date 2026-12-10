using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Cliente");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).HasMaxLength(100).IsRequired();
            builder.Property(x => x.NomeFantasia).HasMaxLength(100);
            builder.Property(x => x.TipoCliente).HasConversion<string>().HasMaxLength(2).IsRequired();
            builder.Property(x => x.CPF).HasMaxLength(14);
            builder.Property(x => x.CNPJ).HasMaxLength(18);
            builder.Property(x => x.Endereco).HasMaxLength(200);
            builder.Property(x => x.Numero).HasMaxLength(12);
            builder.Property(x => x.Complemento).HasMaxLength(100);
            builder.Property(x => x.Bairro).HasMaxLength(100);
            builder.Property(x => x.Cidade).HasMaxLength(100);
            builder.Property(x => x.Estado).HasMaxLength(2);
            builder.Property(x => x.CEP).HasMaxLength(20);
            builder.Property(x => x.Telefone).HasMaxLength(20);
            builder.Property(x => x.Email).HasMaxLength(150);
            builder.Property(x => x.AsaasCustomerId).HasMaxLength(80);
            builder.Property(x => x.VersaoTermosAceita).HasMaxLength(30);
            builder.Property(x => x.AceiteTermosEmUtc).HasColumnType("timestamp without time zone");
            builder.Ignore(x => x.Documento);
        }
    }
}
