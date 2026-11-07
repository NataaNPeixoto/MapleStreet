using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class PersonagemConfiguracao : IEntityTypeConfiguration<Personagem>
{
    public void Configure(EntityTypeBuilder<Personagem> personagem)
    {
        personagem.ToTable("Personagens");
        personagem.HasKey(p => p.Id);
        personagem.Property(p => p.Codigo).HasMaxLength(40).IsRequired();
        personagem.HasIndex(p => p.Codigo).IsUnique();
        personagem.Property(p => p.Nome).HasMaxLength(60).IsRequired();
        personagem.Property(p => p.Personalidade).HasMaxLength(500).IsRequired();
        personagem.Property(p => p.JeitoDeFalar).HasMaxLength(500).IsRequired();
        personagem.Property(p => p.VozAzure).HasMaxLength(100);

        personagem.HasData(
            new { Id = 1, Codigo = "lia", Nome = "Lia", Figurante = false,
                  Personalidade = "24 anos, designer recém-chegada à cidade. Curiosa, animada, meio atrapalhada.",
                  JeitoDeFalar = "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende." },
            new { Id = 2, Codigo = "oliver", Nome = "Oliver", Figurante = false,
                  Personalidade = "32 anos, colega de apartamento da Lia, cozinheiro amador. Sarcástico, mas gentil.",
                  JeitoDeFalar = "Ironia leve e comentários sobre comida; nunca é grosseiro." },
            new { Id = 3, Codigo = "grace", Nome = "Grace", Figurante = false,
                  Personalidade = "63 anos, vizinha aposentada, ex-comissária de bordo. Contadora de histórias, viajada.",
                  JeitoDeFalar = "Calma e calorosa; adora lembrar de viagens com \"When I was...\"." },
            new { Id = 4, Codigo = "theo", Nome = "Theo", Figurante = false,
                  Personalidade = "10 anos, neto da Grace. Pergunta tudo.",
                  JeitoDeFalar = "Frases muito simples e diretas; começa muitas falas com \"Why\" ou \"Can we\"." },
            new { Id = 5, Codigo = "priya", Nome = "Priya", Figurante = false,
                  Personalidade = "29 anos, médica residente que mora no andar de cima. Prática, rápida, gentil no aperto.",
                  JeitoDeFalar = "Objetiva e tranquilizadora; dá instruções claras." },
            new { Id = 6, Codigo = "marcus", Nome = "Marcus", Figurante = false,
                  Personalidade = "47 anos, dono do café da esquina. Caloroso, fofoqueiro, conhece todo mundo.",
                  JeitoDeFalar = "Simpático e falante; chama os clientes pelo nome; adora uma novidade do bairro." },
            new { Id = 7, Codigo = "garcom", Nome = "Ben", Figurante = true,
                  Personalidade = "Garçom do restaurante. Educado e eficiente.",
                  JeitoDeFalar = "Frases de atendimento: \"Are you ready to order?\", \"Anything else?\"." },
            new { Id = 8, Codigo = "farmaceutico", Nome = "Mr. Lee", Figurante = true,
                  Personalidade = "Farmacêutico do bairro. Atencioso e cuidadoso.",
                  JeitoDeFalar = "Explica a posologia devagar e confirma se o cliente entendeu." },
            new { Id = 9, Codigo = "colega", Nome = "Maya", Figurante = true,
                  Personalidade = "Colega de mesa da Lia no estúdio. Prestativa e bem-humorada.",
                  JeitoDeFalar = "Informal e amigável; oferece ajuda." },
            new { Id = 10, Codigo = "chefe", Nome = "Mrs. Carter", Figurante = true,
                  Personalidade = "Chefe do estúdio de design. Exigente, mas justa.",
                  JeitoDeFalar = "Educada e direta; fala de prazos e reuniões." });
    }
}
