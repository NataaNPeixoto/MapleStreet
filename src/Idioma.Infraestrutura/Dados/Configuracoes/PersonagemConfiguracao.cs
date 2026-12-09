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
        personagem.Property(p => p.Voz).HasMaxLength(50);

        personagem.HasData(
            new { Id = 1, Codigo = "lia", Nome = "Lia", Voz = "af_heart", Figurante = false,
                  Personalidade = "24 anos, designer recém-chegada à cidade. Curiosa, animada, meio atrapalhada.",
                  JeitoDeFalar = "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende." },
            new { Id = 2, Codigo = "oliver", Nome = "Oliver", Voz = "am_adam", Figurante = false,
                  Personalidade = "32 anos, colega de apartamento da Lia, cozinheiro amador. Sarcástico, mas gentil.",
                  JeitoDeFalar = "Ironia leve e comentários sobre comida; nunca é grosseiro." },
            new { Id = 3, Codigo = "grace", Nome = "Grace", Voz = "af_sarah", Figurante = false,
                  Personalidade = "63 anos, vizinha aposentada, ex-comissária de bordo. Contadora de histórias, viajada.",
                  JeitoDeFalar = "Calma e calorosa; adora lembrar de viagens com \"When I was...\"." },
            new { Id = 4, Codigo = "theo", Nome = "Theo", Voz = "af_sky", Figurante = false,
                  Personalidade = "10 anos, neto da Grace. Pergunta tudo.",
                  JeitoDeFalar = "Frases muito simples e diretas; começa muitas falas com \"Why\" ou \"Can we\"." },
            new { Id = 5, Codigo = "priya", Nome = "Priya", Voz = "af_nicole", Figurante = false,
                  Personalidade = "29 anos, médica residente que mora no andar de cima. Prática, rápida, gentil no aperto.",
                  JeitoDeFalar = "Objetiva e tranquilizadora; dá instruções claras." },
            new { Id = 6, Codigo = "marcus", Nome = "Marcus", Voz = "am_michael", Figurante = false,
                  Personalidade = "47 anos, dono do café da esquina. Caloroso, fofoqueiro, conhece todo mundo.",
                  JeitoDeFalar = "Simpático e falante; chama os clientes pelo nome; adora uma novidade do bairro." },
            new { Id = 7, Codigo = "garcom", Nome = "Ben", Voz = "am_eric", Figurante = true,
                  Personalidade = "Garçom do restaurante. Educado e eficiente.",
                  JeitoDeFalar = "Frases de atendimento: \"Are you ready to order?\", \"Anything else?\"." },
            new { Id = 8, Codigo = "farmaceutico", Nome = "Mr. Lee", Voz = "am_onyx", Figurante = true,
                  Personalidade = "Farmacêutico do bairro. Atencioso e cuidadoso.",
                  JeitoDeFalar = "Explica a posologia devagar e confirma se o cliente entendeu." },
            new { Id = 9, Codigo = "colega", Nome = "Maya", Voz = "af_jessica", Figurante = true,
                  Personalidade = "Colega de mesa da Lia no estúdio. Prestativa e bem-humorada.",
                  JeitoDeFalar = "Informal e amigável; oferece ajuda." },
            new { Id = 10, Codigo = "chefe", Nome = "Mrs. Carter", Voz = "af_kore", Figurante = true,
                  Personalidade = "Chefe do estúdio de design. Exigente, mas justa.",
                  JeitoDeFalar = "Educada e direta; fala de prazos e reuniões." },
            // Entrega 16: figurantes do Mercado e da Estação (vozes americanas ainda não usadas).
            new { Id = 11, Codigo = "caixa", Nome = "Rosa", Voz = "af_bella", Figurante = true,
                  Personalidade = "Caixa do mercado da Maple Street. Rápida, sorridente e conversadeira com os clientes de sempre.",
                  JeitoDeFalar = "Frases curtas de caixa: \"Do you need a bag?\", \"Cash or card?\"; comenta as compras do cliente." },
            new { Id = 12, Codigo = "bilheteiro", Nome = "Frank", Voz = "am_fenrir", Figurante = true,
                  Personalidade = "Bilheteiro da estação há trinta anos. Paciente e calmo; sabe todos os horários de cor.",
                  JeitoDeFalar = "Fala devagar e claro; repete horários e plataformas: \"Platform two, at ten fifteen.\"." },
            // Entrega 17: um figurante novo por lugar da Maple Avenue (vozes americanas ainda não usadas).
            new { Id = 13, Codigo = "recepcionista", Nome = "Sofia", Voz = "af_aoede", Figurante = true,
                  Personalidade = "Recepcionista do Avenue Hotel. Elegante, atenciosa e sempre com uma solução; adora indicar passeios.",
                  JeitoDeFalar = "Cortês e um pouco formal: \"Certainly!\", \"I'll be happy to...\", \"I do apologize.\"; oferece alternativas." },
            new { Id = 14, Codigo = "entrevistador", Nome = "Mr. Hayes", Voz = "am_puck", Figurante = true,
                  Personalidade = "Diretor de criação da Avenue Creative. Direto, curioso e exigente, mas com senso de humor.",
                  JeitoDeFalar = "Perguntas abertas e de acompanhamento: \"Tell me about a time when...\", \"What would you do if...?\"; resume o que ouviu." },
            new { Id = 15, Codigo = "enfermeira", Nome = "Dana", Voz = "af_nova", Figurante = true,
                  Personalidade = "Enfermeira da clínica da Maple Avenue. Eficiente e calorosa; deixa o paciente à vontade.",
                  JeitoDeFalar = "Perguntas de rotina, uma de cada vez: \"How long have you had...?\", \"On a scale of one to ten...\"; tranquiliza." },
            new { Id = 16, Codigo = "proprietario", Nome = "Mr. Russo", Voz = "am_liam", Figurante = true,
                  Personalidade = "Proprietário do prédio da Maple Avenue. Falante, orgulhoso do imóvel e cheio de regras.",
                  JeitoDeFalar = "Elogia o apartamento sem parar (\"Trust me...\", \"You won't find a better place.\"); fala de regras com \"must\" e \"have to\"." });
    }
}
