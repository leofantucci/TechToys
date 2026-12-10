using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechToysDomain;

namespace TechToysRepository.Mapping
{
    public class EstoqueMap : IEntityTypeConfiguration<Estoque>
    {
        public void Configure(EntityTypeBuilder<Estoque> builder)
        {
            builder.ToTable("Estoque");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.TipoItem).IsRequired();
            builder.Property(x => x.ItemId);
            builder.Property(x => x.Quantidade).HasPrecision(18, 3);
            builder.Property(x => x.Unidade_Medida);
            builder.HasIndex(x => new { x.TipoItem, x.ItemId }).IsUnique();
        }
    }

    public class MovimentacaoEstoqueMap : IEntityTypeConfiguration<MovimentacaoEstoque>
    {
        public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
        {
            builder.ToTable("MovimentacoesEstoque");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.TipoItem);
            builder.Property(x => x.ItemId);
            builder.Property(x => x.NomeItem);
            builder.Property(x => x.Operacao);
            builder.Property(x => x.Quantidade);
            builder.Property(x => x.Unidade);
            builder.Property(x => x.Origem);
            builder.Property(x => x.ReferenciaId);
            builder.Property(x => x.DataHora).HasColumnType("timestamp without time zone");
            builder.Property(x => x.Usuario);
            builder.HasIndex(x => x.DataHora);
        }
    }
}
