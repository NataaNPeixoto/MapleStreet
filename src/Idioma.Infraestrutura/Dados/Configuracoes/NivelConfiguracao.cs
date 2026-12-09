using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

/// Os níveis, cada um com o seu bairro e a sua ajuda (spec 2026-12-07 §4.3; ADR 018). A2 = Maple Street, com a ajuda
/// de sempre; B1 = Maple Avenue, com perguntas em inglês, tradução escondida e escuta da frase inteira; B2 só como
/// "em breve" (sem lugares). A Ordem 1 fica livre para um futuro A1.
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
        nivel.Property(n => n.Bairro).HasMaxLength(60).IsRequired();

        nivel.HasData(new
        {
            Id = 1,
            Codigo = "A2",
            Nome = "Básico",
            Ordem = 2,
            Regras = "Tempos verbais: presente simples e contínuo, passado simples, going to, can/could, would like.\n"
                   + "Frases curtas: o limite de palavras por frase é o do degrau (10, 12 e 14 nos degraus 1, 2 e 3).\n"
                   + "Vocabulário do cotidiano, mais o vocabulário-alvo do degrau.",
            Bairro = "Maple Street",
            PerguntasEmIngles = false,
            TraducaoEscondida = false,
            DevagarSoDepoisDeOuvir = false,
            EscutaFraseInteira = false,
            MinimoDeFalas = 8,
            MaximoDeFalas = 14,
        },
        // Entrega 17: os 4 lugares da Maple Avenue (temas 7 a 10).
        new
        {
            Id = 2,
            Codigo = "B1",
            Nome = "Intermediário",
            Ordem = 3,
            Regras = "Tempos verbais do A2, mais present perfect (I've lived..., Have you ever...?), past continuous "
                   + "(I was walking when...), will e going to, condicionais do 1º e do 2º tipo (If it rains, we'll...; "
                   + "If I were you, I'd...) e should/must/have to.\n"
                   + "Frases: o limite de palavras por frase é o do degrau (14, 16 e 18 nos degraus 1, 2 e 3).\n"
                   + "Opinião e narração: os personagens dão opiniões e as justificam (I think..., In my opinion..., because...) "
                   + "e contam o que aconteceu.\n"
                   + "Vocabulário do cotidiano, de viagem, trabalho, saúde e moradia, mais o vocabulário-alvo do degrau.",
            Bairro = "Maple Avenue",
            PerguntasEmIngles = true,
            TraducaoEscondida = true,
            DevagarSoDepoisDeOuvir = false,
            EscutaFraseInteira = true,
            MinimoDeFalas = 10,
            MaximoDeFalas = 16,
        },
        // Sem lugares ainda: o próximo nível do B1 aparece como "em breve" (entrega 18).
        new
        {
            Id = 3,
            Codigo = "B2",
            Nome = "Intermediário superior",
            Ordem = 4,
            Regras = "A definir na entrega 18.",
            Bairro = "Maple Heights",
            PerguntasEmIngles = true,
            TraducaoEscondida = true,
            DevagarSoDepoisDeOuvir = true,
            EscutaFraseInteira = true,
            MinimoDeFalas = 10,
            MaximoDeFalas = 18,
        });
    }
}
