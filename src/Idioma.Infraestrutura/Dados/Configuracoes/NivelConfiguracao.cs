using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class NivelConfiguracao : IEntityTypeConfiguration<Nivel>
{
    public void Configure(EntityTypeBuilder<Nivel> nivel)
    {
        nivel.ToTable("Niveis");
        nivel.HasKey(n => n.Id);
        nivel.Property(n => n.Codigo).HasMaxLength(5).IsRequired();
        nivel.HasIndex(n => n.Codigo).IsUnique();
        nivel.Property(n => n.Nome).HasMaxLength(60).IsRequired();
        nivel.Property(n => n.Regras).HasMaxLength(2000).IsRequired();

        nivel.HasData(new
        {
            Id = 1,
            Codigo = "A2",
            Nome = "Básico",
            Ordem = 2,
            Regras = "Tempos verbais: presente simples e contínuo, passado simples, going to, can/could, would like.\n"
                   + "Frases com no máximo 12 palavras.\n"
                   + "Vocabulário do cotidiano, mais o vocabulário-alvo do tema."
        });
    }
}
