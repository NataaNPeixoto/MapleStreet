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
        tema.Property(t => t.Situacoes).HasMaxLength(2000).IsRequired();
        tema.Property(t => t.VocabularioAlvo).HasMaxLength(2000).IsRequired();
        tema.Property(t => t.AcertoMinimo).HasPrecision(3, 2);
        tema.HasOne(t => t.Nivel).WithMany(n => n.Temas).HasForeignKey(t => t.NivelId);

        tema.HasData(
            new
            {
                Id = 1, NivelId = 1, Codigo = "cafe", Nome = "Café", Ordem = 1, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Pedidos rápidos e conversa no café da esquina da Maple Street.",
                Cenario = "Maple Café, o café da esquina. Marcus atende no balcão e conhece todo mundo do bairro.",
                Situacoes = "pedir no balcão\nperguntar uma recomendação\npagar e receber o troco\nconversa rápida sobre o bairro",
                VocabularioAlvo = "coffee\nlatte\ntea\nmuffin\nsmall\nlarge\nto go\nhere you are\nhow much\nrecommend"
            },
            new
            {
                Id = 2, NivelId = 1, Codigo = "restaurante", Nome = "Restaurante", Ordem = 2, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Reserva, cardápio, pedido e conta num restaurante.",
                Cenario = "Um restaurante no centro. Lia janta com Oliver, que é cozinheiro amador e opina sobre tudo. Ben é o garçom.",
                Situacoes = "reservar uma mesa\nler o cardápio\npedir entrada e prato principal\nfalar de uma alergia\npedir a conta\ndeixar gorjeta",
                VocabularioAlvo = "reservation\nmenu\nstarter\nmain course\ndessert\nallergic\nwaiter\nbill\ncheck\ntip"
            },
            new
            {
                Id = 3, NivelId = 1, Codigo = "saude", Nome = "Saúde e farmácia", Ordem = 3, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "Sintomas, remédios e horários na farmácia e com a Priya.",
                Cenario = "A farmácia do bairro e o prédio da Maple Street. Priya é médica residente e mora no andar de cima; Mr. Lee é o farmacêutico.",
                Situacoes = "descrever sintomas\npedir um remédio\nentender a posologia\nmarcar um horário\npedir conselho a uma vizinha médica",
                VocabularioAlvo = "headache\nfever\ncough\nsore throat\nmedicine\npill\ntwice a day\nprescription\npharmacy\nfeel better"
            },
            new
            {
                Id = 4, NivelId = 1, Codigo = "trabalho", Nome = "Trabalho", Ordem = 4, MinimoDeHistorias = 3, AcertoMinimo = 0.80m,
                Descricao = "O dia a dia da Lia no novo emprego de designer.",
                Cenario = "O estúdio de design onde a Lia começou a trabalhar. Maya é a colega de mesa e Mrs. Carter é a chefe.",
                Situacoes = "primeiro dia de trabalho\napresentar-se aos colegas\npedir ajuda\nmarcar uma reunião\nfalar da rotina",
                VocabularioAlvo = "meeting\ncolleague\nboss\ndeadline\nproject\nemail\nschedule\nbreak\nfinish\nhelp"
            });
    }
}
