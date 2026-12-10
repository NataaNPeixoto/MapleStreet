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
        personagem.Property(p => p.Genero).HasConversion<string>().HasMaxLength(20);

        personagem.HasData(
            new { Id = 1, Codigo = "lia", Nome = "Lia", Voz = "af_heart", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "24 anos, designer recém-chegada à cidade. Curiosa, animada, meio atrapalhada.",
                  JeitoDeFalar = "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende." },
            new { Id = 2, Codigo = "oliver", Nome = "Oliver", Voz = "am_adam", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "32 anos, colega de apartamento do protagonista, cozinheiro amador. Sarcástico, mas gentil.",
                  JeitoDeFalar = "Ironia leve e comentários sobre comida; nunca é grosseiro." },
            new { Id = 3, Codigo = "grace", Nome = "Grace", Voz = "af_sarah", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "63 anos, vizinha aposentada, ex-comissária de bordo. Contadora de histórias, viajada.",
                  JeitoDeFalar = "Calma e calorosa; adora lembrar de viagens com \"When I was...\"." },
            new { Id = 4, Codigo = "theo", Nome = "Theo", Voz = "af_sky", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "10 anos, neto da Grace. Pergunta tudo.",
                  JeitoDeFalar = "Frases muito simples e diretas; começa muitas falas com \"Why\" ou \"Can we\"." },
            new { Id = 5, Codigo = "priya", Nome = "Priya", Voz = "af_nicole", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "29 anos, médica residente que mora no andar de cima. Prática, rápida, gentil no aperto.",
                  JeitoDeFalar = "Objetiva e tranquilizadora; dá instruções claras." },
            new { Id = 6, Codigo = "marcus", Nome = "Marcus", Voz = "am_michael", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "47 anos, dono do café da esquina. Caloroso, fofoqueiro, conhece todo mundo.",
                  JeitoDeFalar = "Simpático e falante; chama os clientes pelo nome; adora uma novidade do bairro." },
            new { Id = 7, Codigo = "garcom", Nome = "Ben", Voz = "am_eric", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Garçom do restaurante. Educado e eficiente.",
                  JeitoDeFalar = "Frases de atendimento: \"Are you ready to order?\", \"Anything else?\"." },
            new { Id = 8, Codigo = "farmaceutico", Nome = "Mr. Lee", Voz = "am_onyx", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Farmacêutico do bairro. Atencioso e cuidadoso.",
                  JeitoDeFalar = "Explica a posologia devagar e confirma se o cliente entendeu." },
            new { Id = 9, Codigo = "colega", Nome = "Maya", Voz = "af_jessica", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Colega de mesa do protagonista no estúdio. Prestativa e bem-humorada.",
                  JeitoDeFalar = "Informal e amigável; oferece ajuda." },
            new { Id = 10, Codigo = "chefe", Nome = "Mrs. Carter", Voz = "af_kore", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Chefe do estúdio de design. Exigente, mas justa.",
                  JeitoDeFalar = "Educada e direta; fala de prazos e reuniões." },
            // Entrega 16: figurantes do Mercado e da Estação (vozes americanas ainda não usadas).
            new { Id = 11, Codigo = "caixa", Nome = "Rosa", Voz = "af_bella", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Caixa do mercado da Maple Street. Rápida, sorridente e conversadeira com os clientes de sempre.",
                  JeitoDeFalar = "Frases curtas de caixa: \"Do you need a bag?\", \"Cash or card?\"; comenta as compras do cliente." },
            new { Id = 12, Codigo = "bilheteiro", Nome = "Frank", Voz = "am_fenrir", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Bilheteiro da estação há trinta anos. Paciente e calmo; sabe todos os horários de cor.",
                  JeitoDeFalar = "Fala devagar e claro; repete horários e plataformas: \"Platform two, at ten fifteen.\"." },
            // Entrega 17: um figurante novo por lugar da Maple Avenue (vozes americanas ainda não usadas).
            new { Id = 13, Codigo = "recepcionista", Nome = "Sofia", Voz = "af_aoede", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Recepcionista do Avenue Hotel. Elegante, atenciosa e sempre com uma solução; adora indicar passeios.",
                  JeitoDeFalar = "Cortês e um pouco formal: \"Certainly!\", \"I'll be happy to...\", \"I do apologize.\"; oferece alternativas." },
            new { Id = 14, Codigo = "entrevistador", Nome = "Mr. Hayes", Voz = "am_puck", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Diretor de criação da Avenue Creative. Direto, curioso e exigente, mas com senso de humor.",
                  JeitoDeFalar = "Perguntas abertas e de acompanhamento: \"Tell me about a time when...\", \"What would you do if...?\"; resume o que ouviu." },
            new { Id = 15, Codigo = "enfermeira", Nome = "Dana", Voz = "af_nova", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Enfermeira da clínica da Maple Avenue. Eficiente e calorosa; deixa o paciente à vontade.",
                  JeitoDeFalar = "Perguntas de rotina, uma de cada vez: \"How long have you had...?\", \"On a scale of one to ten...\"; tranquiliza." },
            new { Id = 16, Codigo = "proprietario", Nome = "Mr. Russo", Voz = "am_liam", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Proprietário do prédio da Maple Avenue. Falante, orgulhoso do imóvel e cheio de regras.",
                  JeitoDeFalar = "Elogia o apartamento sem parar (\"Trust me...\", \"You won't find a better place.\"); fala de regras com \"must\" e \"have to\"." },
            // Entrega 18: um figurante novo por lugar da Maple Heights. Restavam três vozes americanas utilizáveis
            // (af_river, af_alloy, am_echo); o Mr. Okafor fica com uma britânica (bm_george), fonemizada em en-us (ADR 019).
            new { Id = 17, Codigo = "editora", Nome = "Nora", Voz = "af_river", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Editora da Heights Gazette há vinte anos. Rápida, exigente com os fatos e generosa com quem aprende.",
                  JeitoDeFalar = "Frases curtas de redação: \"Who said that?\", \"Check it twice.\", \"We go to print at nine.\"; pede fontes e datas." },
            new { Id = 18, Codigo = "presidente", Nome = "Mr. Okafor", Voz = "bm_george", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Presidente da associação de moradores da Maple Heights. Diplomata, paciente e bem-humorado; morou anos em Londres.",
                  JeitoDeFalar = "Conduz a reunião com cortesia: \"Let's hear both sides.\", \"Does anyone disagree?\"; resume o que cada um disse." },
            new { Id = 19, Codigo = "gerente", Nome = "Kenji", Voz = "am_echo", Genero = Genero.Masculino, Figurante = true,
                  Personalidade = "Gerente de projeto da Heights Tower. Organizado, calmo e direto; gosta de números e de prazos cumpridos.",
                  JeitoDeFalar = "Objetivo e educado: \"What's the status?\", \"Could you possibly...?\"; elogia antes de criticar." },
            new { Id = 20, Codigo = "programadora", Nome = "Ruby", Voz = "af_alloy", Genero = Genero.Feminino, Figurante = true,
                  Personalidade = "Programadora do Heights Cinema Club. Apaixonada por cinema, entusiasmada e teimosa nas opiniões.",
                  JeitoDeFalar = "Exagera de propósito (\"absolutely fascinating\", \"utterly brilliant\"); adora perguntar \"So, what did you think?\"." },
            // Entrega 19 (ADR 020): elenco exclusivo por lugar. Os papéis do B1 e do B2 que repetiam personagens do A2 passam
            // para personagens novos, cada um num lugar só. Restava uma voz americana (am_santa); as outras são britânicas,
            // fonemizadas em en-us como o bm_george (ADR 019). Não são figurantes: ficam no meio do palco, como quem substituem.
            new { Id = 21, Codigo = "hospede", Nome = "Walter", Voz = "am_santa", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "72 anos, hóspede do Avenue Hotel. Engenheiro aposentado que já viajou o mundo todo e conhece hotéis de todo canto.",
                  JeitoDeFalar = "Calmo e bem-humorado; começa lembranças com \"When I was in...\" ou \"Back in...\"; dá conselhos de viajante experiente." },
            new { Id = 22, Codigo = "assistente", Nome = "Chloe", Voz = "bf_alice", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "26 anos, assistente da Avenue Creative. Recebe os candidatos, organiza as entrevistas e ajuda cada um a se preparar.",
                  JeitoDeFalar = "Rápida e encorajadora: \"You'll be fine!\", \"Let's go over it once more.\"; ensaia perguntas com quem vai ser entrevistado." },
            new { Id = 23, Codigo = "medico", Nome = "Dr. Bennett", Voz = "bm_daniel", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "50 anos, médico da clínica da Maple Avenue. Calmo, preciso e gentil; explica tudo sem pressa.",
                  JeitoDeFalar = "Pergunta e explica em passos curtos: \"Let's take a look.\", \"Here's what I want you to do.\"; tranquiliza o paciente." },
            new { Id = 24, Codigo = "inquilino", Nome = "Leo", Voz = "bm_fable", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "28 anos, amigo do protagonista, com quem vai dividir o apartamento. Músico, otimista e meio distraído com as contas.",
                  JeitoDeFalar = "Empolgado e informal: \"No way!\", \"Come on, it's perfect!\"; sonha alto e deixa as contas para o protagonista." },
            new { Id = 25, Codigo = "estagiario", Nome = "Sam", Voz = "bm_lewis", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "22 anos, repórter estagiário da Heights Gazette. Ansioso para mostrar serviço, rápido e às vezes apressado com os fatos.",
                  JeitoDeFalar = "Fala rápido e com entusiasmo; pergunta tudo à editora: \"Can I write it?\", \"Is it going on the front page?\"." },
            new { Id = 26, Codigo = "moradora", Nome = "Mrs. Kim", Voz = "bf_isabella", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "68 anos, moradora antiga da Maple Heights. Prática, cuidadosa com o dinheiro da associação e com opinião sobre tudo.",
                  JeitoDeFalar = "Educada e firme: \"With all due respect...\", \"I'm not convinced.\"; lembra como o bairro era antes." },
            new { Id = 27, Codigo = "socia", Nome = "Ava", Voz = "bf_emma", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "31 anos, sócia do protagonista no app de receitas: escreve as receitas e cuida dos números. Ambiciosa, prática e direta.",
                  JeitoDeFalar = "Objetiva, com números na ponta da língua: \"Let's be realistic.\", \"The numbers say...\"; propõe soluções rápidas." },
            new { Id = 28, Codigo = "cinefila", Nome = "Zoe", Voz = "bf_lily", Genero = Genero.Feminino, Figurante = false,
                  Personalidade = "27 anos, amiga cinéfila do protagonista. Vê três filmes por semana, ama mistério e não tem paciência para filme lento.",
                  JeitoDeFalar = "Animada e opinativa: \"Trust me, you'll love it.\", \"I'm not so sure.\"; adora inventar teorias sobre o final." },
            // Entrega 20 (ADR 021): o segundo protagonista, escolhido ao criar a conta. Participa de todos os temas, como a Lia.
            // As 28 vozes em inglês do Kokoro já estão em uso: a dele é uma mistura de duas vozes masculinas americanas.
            new { Id = 29, Codigo = "noah", Nome = "Noah", Voz = "am_fenrir+am_puck", Genero = Genero.Masculino, Figurante = false,
                  Personalidade = "24 anos, designer recém-chegado à cidade. Curioso, animado, meio atrapalhado.",
                  JeitoDeFalar = "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende." });
    }
}
