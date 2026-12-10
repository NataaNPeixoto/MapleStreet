using Idioma.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Idioma.Infraestrutura.Dados.Configuracoes;

public sealed class TemaConfiguracao : IEntityTypeConfiguration<Tema>
{
    public void Configure(EntityTypeBuilder<Tema> tema)
    {
        tema.ToTable("Temas");
        tema.HasKey(t => t.Id);
        tema.Property(t => t.Codigo).HasMaxLength(40).IsRequired();
        tema.HasIndex(t => t.Codigo).IsUnique();
        tema.Property(t => t.Nome).HasMaxLength(80).IsRequired();
        tema.Property(t => t.Descricao).HasMaxLength(300).IsRequired();
        tema.Property(t => t.Cenario).HasMaxLength(1000).IsRequired();
        tema.HasOne(t => t.Nivel).WithMany(n => n.Temas).HasForeignKey(t => t.NivelId);

        tema.HasData(
            new
            {
                Id = 1, NivelId = 1, Codigo = "cafe", Nome = "Café", Ordem = 1,
                Descricao = "Pedidos rápidos e conversa no café da esquina da Maple Street.",
                Cenario = "Maple Café, o café da esquina. Marcus atende no balcão e conhece todo mundo do bairro."
            },
            new
            {
                Id = 2, NivelId = 1, Codigo = "restaurante", Nome = "Restaurante", Ordem = 2,
                Descricao = "Reserva, cardápio, pedido e conta num restaurante.",
                Cenario = "Um restaurante no centro. O protagonista janta com Oliver, que é cozinheiro amador e opina sobre tudo. Ben é o garçom."
            },
            new
            {
                Id = 3, NivelId = 1, Codigo = "saude", Nome = "Saúde e farmácia", Ordem = 3,
                Descricao = "Sintomas, remédios e horários na farmácia e com a Priya.",
                Cenario = "A farmácia do bairro e o prédio da Maple Street. Priya é médica residente e mora no andar de cima; Mr. Lee é o farmacêutico."
            },
            new
            {
                Id = 4, NivelId = 1, Codigo = "trabalho", Nome = "Trabalho", Ordem = 4,
                Descricao = "O dia a dia no novo emprego de designer.",
                Cenario = "O estúdio de design onde o protagonista começou a trabalhar. Maya é a colega de mesa e Mrs. Carter é a chefe."
            },
            // Entrega 16 (spec 2026-12-07 §3): os dois lugares novos do A2.
            new
            {
                Id = 5, NivelId = 1, Codigo = "mercado", Nome = "Mercado", Ordem = 5,
                Descricao = "Achar, pesar e pagar as compras no mercadinho da Maple Street.",
                Cenario = "O Fresh Market, mercadinho de frutas e mantimentos da Maple Street. O protagonista faz as compras da semana com a Grace, "
                    + "a vizinha que conhece cada corredor; Rosa é a caixa."
            },
            new
            {
                Id = 6, NivelId = 1, Codigo = "estacao", Nome = "Estação", Ordem = 6,
                Descricao = "Bilhetes, plataformas e trens atrasados na estação do bairro.",
                Cenario = "A estação de trem da Maple Street. O protagonista leva o Theo, neto da Grace, para passear no centro da cidade; "
                    + "Frank vende os bilhetes no guichê e sabe todos os horários de cor."
            },
            // Entrega 17 (spec 2026-12-07 §4.2): os quatro lugares do B1, na Maple Avenue. Ordem 7 a 10 continua a do A2
            // (o Histórico ordena os lugares pela Ordem, sem separar por nível).
            new
            {
                Id = 7, NivelId = 2, Codigo = "hotel", Nome = "Hotel", Ordem = 7,
                Descricao = "Check-in, reclamações e passeios no hotel da Maple Avenue.",
                Cenario = "O Avenue Hotel, na Maple Avenue. O apartamento do protagonista está em pintura e ele passa uns dias no hotel; "
                    + "na recepção conhece o Walter, hóspede e engenheiro aposentado que já se hospedou em hotéis do mundo inteiro e adora dar palpites. "
                    + "Sofia é a recepcionista."
            },
            new
            {
                Id = 8, NivelId = 2, Codigo = "entrevista", Nome = "Entrevista de emprego", Ordem = 8,
                Descricao = "Preparar, encarar e negociar uma entrevista numa agência da Maple Avenue.",
                Cenario = "A Avenue Creative, agência de design da Maple Avenue. O protagonista se candidata a uma vaga de designer sênior; "
                    + "a Chloe, assistente da agência, recebe os candidatos e ajuda cada um a se preparar. Mr. Hayes é o diretor de criação."
            },
            new
            {
                Id = 9, NivelId = 2, Codigo = "consulta", Nome = "Consulta médica", Ordem = 9,
                Descricao = "Contar sintomas, explicar o que aconteceu e seguir o tratamento na clínica.",
                Cenario = "A clínica da Maple Avenue. O protagonista vai à consulta com o Dr. Bennett, o médico da clínica; "
                    + "Dana é a enfermeira que faz a triagem e explica o tratamento."
            },
            new
            {
                Id = 10, NivelId = 2, Codigo = "apartamento", Nome = "Alugar apartamento", Ordem = 10,
                Descricao = "Visitar, comparar e fechar o aluguel de um apartamento maior.",
                Cenario = "Um prédio antigo e reformado na Maple Avenue. O protagonista e o Leo, um amigo músico, procuram um apartamento para dividir; "
                    + "Mr. Russo é o proprietário, orgulhoso do prédio e cheio de regras."
            },
            // Entrega 18 (spec 2026-12-07 §4.4): os quatro lugares do B2, na Maple Heights — opinião, trabalho e notícias.
            new
            {
                Id = 11, NivelId = 3, Codigo = "jornal", Nome = "Redação do jornal", Ordem = 11,
                Descricao = "Manchetes, entrevistas e o fechamento da edição na Heights Gazette.",
                Cenario = "A redação da Heights Gazette, o jornal do bairro, na Maple Heights. O protagonista faz o design das páginas e ajuda nas "
                    + "matérias; o Sam é o repórter estagiário, rápido e ansioso para mostrar serviço. Nora é a editora, exigente com os fatos."
            },
            new
            {
                Id = 12, NivelId = 3, Codigo = "assembleia", Nome = "Associação de moradores", Ordem = 12,
                Descricao = "Opinar, argumentar e chegar a um acordo nas reuniões da associação.",
                Cenario = "O salão da associação de moradores da Maple Heights, onde os vizinhos decidem o que fazer com a praça e as ruas. "
                    + "A Mrs. Kim, moradora antiga da Heights, tem opinião sobre tudo e cuida de cada centavo. Mr. Okafor é o presidente da associação."
            },
            new
            {
                Id = 13, NivelId = 3, Codigo = "escritorio", Nome = "Escritório", Ordem = 13,
                Descricao = "Apresentar resultados, negociar prazos e dar feedback num escritório da Heights Tower.",
                Cenario = "Um escritório de vidro na Heights Tower. O protagonista e a Ava tocam juntos um app de receitas (o protagonista faz o design, a Ava as "
                    + "receitas e os números); Kenji é o gerente de projeto que acompanha prazos, números e lançamentos."
            },
            new
            {
                Id = 14, NivelId = 3, Codigo = "cineclube", Nome = "Cineclube", Ordem = 14,
                Descricao = "Recomendar, criticar e discutir finais de filmes no cineclube da Maple Heights.",
                Cenario = "O Heights Cinema Club, um cinema de rua com marquise de letras na Maple Heights. O protagonista e a Zoe, amiga cinéfila que vê três filmes "
                    + "por semana, vão às sessões de sexta; Ruby é a programadora que escolhe os filmes e adora uma discussão."
            });
    }
}
