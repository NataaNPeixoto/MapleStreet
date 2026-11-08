using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class RespostaDaTentativaConfiguracao : IEntityTypeConfiguration<RespostaDaTentativa>
{
    public void Configure(EntityTypeBuilder<RespostaDaTentativa> resposta)
    {
        resposta.ToTable("RespostasDasTentativas");
        resposta.HasKey(r => new { r.TentativaId, r.IndiceDoPasso });
        resposta.Property(r => r.RespostaDada).HasMaxLength(200).IsRequired();
    }
}
