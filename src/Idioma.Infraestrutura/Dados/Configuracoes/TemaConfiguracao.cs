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
                Cenario = "Um restaurante no centro. Lia janta com Oliver, que é cozinheiro amador e opina sobre tudo. Ben é o garçom."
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
                Descricao = "O dia a dia da Lia no novo emprego de designer.",
                Cenario = "O estúdio de design onde a Lia começou a trabalhar. Maya é a colega de mesa e Mrs. Carter é a chefe."
            },
            // Entrega 16 (spec 2026-12-07 §3): os dois lugares novos do A2.
            new
            {
                Id = 5, NivelId = 1, Codigo = "mercado", Nome = "Mercado", Ordem = 5,
                Descricao = "Achar, pesar e pagar as compras no mercadinho da Maple Street.",
                Cenario = "O Fresh Market, mercadinho de frutas e mantimentos da Maple Street. A Lia faz as compras da semana com a Grace, "
                    + "a vizinha que conhece cada corredor; Rosa é a caixa."
            },
            new
            {
                Id = 6, NivelId = 1, Codigo = "estacao", Nome = "Estação", Ordem = 6,
                Descricao = "Bilhetes, plataformas e trens atrasados na estação do bairro.",
                Cenario = "A estação de trem da Maple Street. A Lia leva o Theo, neto da Grace, para passear no centro da cidade; "
                    + "Frank vende os bilhetes no guichê e sabe todos os horários de cor."
            });
    }
}
