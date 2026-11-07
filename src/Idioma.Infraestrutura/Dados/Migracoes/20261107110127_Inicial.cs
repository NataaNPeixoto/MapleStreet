using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Idioma.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Niveis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    Regras = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Niveis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personagens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Personalidade = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    JeitoDeFalar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VozAzure = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Figurante = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personagens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Temas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NivelId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Cenario = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Situacoes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    VocabularioAlvo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    MinimoDeHistorias = table.Column<int>(type: "int", nullable: false),
                    AcertoMinimo = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    Ordem = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Temas_Niveis_NivelId",
                        column: x => x.NivelId,
                        principalTable: "Niveis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NivelAtualId = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Niveis_NivelAtualId",
                        column: x => x.NivelAtualId,
                        principalTable: "Niveis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TemasPersonagens",
                columns: table => new
                {
                    TemaId = table.Column<int>(type: "int", nullable: false),
                    PersonagemId = table.Column<int>(type: "int", nullable: false),
                    Protagonista = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemasPersonagens", x => new { x.TemaId, x.PersonagemId });
                    table.ForeignKey(
                        name: "FK_TemasPersonagens_Personagens_PersonagemId",
                        column: x => x.PersonagemId,
                        principalTable: "Personagens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TemasPersonagens_Temas_TemaId",
                        column: x => x.TemaId,
                        principalTable: "Temas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Niveis",
                columns: new[] { "Id", "Codigo", "Nome", "Ordem", "Regras" },
                values: new object[] { 1, "A2", "Básico", 2, "Tempos verbais: presente simples e contínuo, passado simples, going to, can/could, would like.\nFrases com no máximo 12 palavras.\nVocabulário do cotidiano, mais o vocabulário-alvo do tema." });

            migrationBuilder.InsertData(
                table: "Personagens",
                columns: new[] { "Id", "Codigo", "Figurante", "JeitoDeFalar", "Nome", "Personalidade", "VozAzure" },
                values: new object[,]
                {
                    { 1, "lia", false, "Frases curtas e entusiasmadas; faz muitas perguntas; admite quando não entende.", "Lia", "24 anos, designer recém-chegada à cidade. Curiosa, animada, meio atrapalhada.", null },
                    { 2, "oliver", false, "Ironia leve e comentários sobre comida; nunca é grosseiro.", "Oliver", "32 anos, colega de apartamento da Lia, cozinheiro amador. Sarcástico, mas gentil.", null },
                    { 3, "grace", false, "Calma e calorosa; adora lembrar de viagens com \"When I was...\".", "Grace", "63 anos, vizinha aposentada, ex-comissária de bordo. Contadora de histórias, viajada.", null },
                    { 4, "theo", false, "Frases muito simples e diretas; começa muitas falas com \"Why\" ou \"Can we\".", "Theo", "10 anos, neto da Grace. Pergunta tudo.", null },
                    { 5, "priya", false, "Objetiva e tranquilizadora; dá instruções claras.", "Priya", "29 anos, médica residente que mora no andar de cima. Prática, rápida, gentil no aperto.", null },
                    { 6, "marcus", false, "Simpático e falante; chama os clientes pelo nome; adora uma novidade do bairro.", "Marcus", "47 anos, dono do café da esquina. Caloroso, fofoqueiro, conhece todo mundo.", null },
                    { 7, "garcom", true, "Frases de atendimento: \"Are you ready to order?\", \"Anything else?\".", "Ben", "Garçom do restaurante. Educado e eficiente.", null },
                    { 8, "farmaceutico", true, "Explica a posologia devagar e confirma se o cliente entendeu.", "Mr. Lee", "Farmacêutico do bairro. Atencioso e cuidadoso.", null },
                    { 9, "colega", true, "Informal e amigável; oferece ajuda.", "Maya", "Colega de mesa da Lia no estúdio. Prestativa e bem-humorada.", null },
                    { 10, "chefe", true, "Educada e direta; fala de prazos e reuniões.", "Mrs. Carter", "Chefe do estúdio de design. Exigente, mas justa.", null }
                });

            migrationBuilder.InsertData(
                table: "Temas",
                columns: new[] { "Id", "AcertoMinimo", "Cenario", "Codigo", "Descricao", "MinimoDeHistorias", "NivelId", "Nome", "Ordem", "Situacoes", "VocabularioAlvo" },
                values: new object[,]
                {
                    { 1, 0.80m, "Maple Café, o café da esquina. Marcus atende no balcão e conhece todo mundo do bairro.", "cafe", "Pedidos rápidos e conversa no café da esquina da Maple Street.", 3, 1, "Café", 1, "pedir no balcão\nperguntar uma recomendação\npagar e receber o troco\nconversa rápida sobre o bairro", "coffee\nlatte\ntea\nmuffin\nsmall\nlarge\nto go\nhere you are\nhow much\nrecommend" },
                    { 2, 0.80m, "Um restaurante no centro. Lia janta com Oliver, que é cozinheiro amador e opina sobre tudo. Ben é o garçom.", "restaurante", "Reserva, cardápio, pedido e conta num restaurante.", 3, 1, "Restaurante", 2, "reservar uma mesa\nler o cardápio\npedir entrada e prato principal\nfalar de uma alergia\npedir a conta\ndeixar gorjeta", "reservation\nmenu\nstarter\nmain course\ndessert\nallergic\nwaiter\nbill\ncheck\ntip" },
                    { 3, 0.80m, "A farmácia do bairro e o prédio da Maple Street. Priya é médica residente e mora no andar de cima; Mr. Lee é o farmacêutico.", "saude", "Sintomas, remédios e horários na farmácia e com a Priya.", 3, 1, "Saúde e farmácia", 3, "descrever sintomas\npedir um remédio\nentender a posologia\nmarcar um horário\npedir conselho a uma vizinha médica", "headache\nfever\ncough\nsore throat\nmedicine\npill\ntwice a day\nprescription\npharmacy\nfeel better" },
                    { 4, 0.80m, "O estúdio de design onde a Lia começou a trabalhar. Maya é a colega de mesa e Mrs. Carter é a chefe.", "trabalho", "O dia a dia da Lia no novo emprego de designer.", 3, 1, "Trabalho", 4, "primeiro dia de trabalho\napresentar-se aos colegas\npedir ajuda\nmarcar uma reunião\nfalar da rotina", "meeting\ncolleague\nboss\ndeadline\nproject\nemail\nschedule\nbreak\nfinish\nhelp" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "CriadoEm", "NivelAtualId", "Nome" },
                values: new object[] { 1, new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Natan" });

            migrationBuilder.InsertData(
                table: "TemasPersonagens",
                columns: new[] { "PersonagemId", "TemaId", "Protagonista" },
                values: new object[,]
                {
                    { 1, 1, true },
                    { 6, 1, false },
                    { 1, 2, true },
                    { 2, 2, false },
                    { 7, 2, false },
                    { 1, 3, true },
                    { 5, 3, false },
                    { 8, 3, false },
                    { 1, 4, true },
                    { 9, 4, false },
                    { 10, 4, false }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Niveis_Codigo",
                table: "Niveis",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personagens_Codigo",
                table: "Personagens",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Temas_Codigo",
                table: "Temas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Temas_NivelId",
                table: "Temas",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_TemasPersonagens_PersonagemId",
                table: "TemasPersonagens",
                column: "PersonagemId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NivelAtualId",
                table: "Usuarios",
                column: "NivelAtualId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TemasPersonagens");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Personagens");

            migrationBuilder.DropTable(
                name: "Temas");

            migrationBuilder.DropTable(
                name: "Niveis");
        }
    }
}
