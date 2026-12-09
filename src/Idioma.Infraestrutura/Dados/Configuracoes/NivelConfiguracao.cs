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
                   + "Frases curtas: o limite de palavras por frase é o do degrau (10, 12 e 14 nos degraus 1, 2 e 3).\n"
                   + "Vocabulário do cotidiano, mais o vocabulário-alvo do degrau."
        },
        // Ainda sem temas: aparece na tela inicial como "em breve" (o conteúdo do B1 vem depois do MVP).
        // Ordem 3 porque o A2 já ocupa a 2 (a 1 fica para um futuro A1).
        new
        {
            Id = 2,
            Codigo = "B1",
            Nome = "Intermediário",
            Ordem = 3,
            Regras = "Tempos verbais do A2, mais presente perfeito, passado contínuo, will e first conditional.\n"
                   + "Frases com no máximo 16 palavras.\n"
                   + "Vocabulário do cotidiano e de opiniões, mais o vocabulário-alvo do tema."
        });
    }
}
