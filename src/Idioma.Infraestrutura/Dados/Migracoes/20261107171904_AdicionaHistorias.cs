using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Idioma.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaHistorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Historias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemaId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: true),
                    Origem = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Situacao = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Conteudo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Historias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Historias_Temas_TemaId",
                        column: x => x.TemaId,
                        principalTable: "Temas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Historias_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Historias",
                columns: new[] { "Id", "Conteudo", "CriadaEm", "Origem", "Situacao", "TemaId", "Titulo", "UsuarioId" },
                values: new object[] { 1, "{\n  \"titulo\": \"A first coffee on Maple Street\",\n  \"tituloPt\": \"O primeiro café na Maple Street\",\n  \"situacao\": \"perguntar uma recomendação\",\n  \"passos\": [\n    { \"tipo\": \"narracao\", \"texto\": \"Lia acabou de se mudar para a Maple Street. Hoje ela entra pela primeira vez no café da esquina.\" },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"feliz\", \"trechos\": [\n      { \"en\": \"Good morning!\", \"pt\": \"Bom dia!\" }, { \"en\": \"Welcome to\", \"pt\": \"Bem-vinda ao\" }, { \"en\": \"Maple Café.\", \"pt\": \"Maple Café.\" } ] },\n    { \"tipo\": \"fala\", \"falante\": \"lia\", \"emocao\": \"feliz\", \"trechos\": [\n      { \"en\": \"Hi!\", \"pt\": \"Oi!\" }, { \"en\": \"I'm Lia.\", \"pt\": \"Eu sou a Lia.\" }, { \"en\": \"I just moved\", \"pt\": \"Eu acabei de me mudar\" }, { \"en\": \"here.\", \"pt\": \"para cá.\" } ] },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"surpresa\", \"trechos\": [\n      { \"en\": \"Oh,\", \"pt\": \"Ah,\" }, { \"en\": \"welcome to\", \"pt\": \"bem-vinda ao\" }, { \"en\": \"the neighborhood!\", \"pt\": \"bairro!\" } ] },\n    { \"tipo\": \"compreensao\", \"termo\": \"neighborhood\", \"pergunta\": \"Por que o Marcus dá as boas-vindas ao bairro?\",\n      \"opcoes\": [\"A Lia acabou de se mudar\", \"A Lia é a nova funcionária do café\", \"Hoje é o aniversário da Lia\"], \"correta\": 0 },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"neutra\", \"trechos\": [\n      { \"en\": \"What would you like\", \"pt\": \"O que você gostaria\" }, { \"en\": \"to drink?\", \"pt\": \"de beber?\" } ] },\n    { \"tipo\": \"suaVez\", \"termo\": \"recommend\", \"pergunta\": \"O que a Lia deveria responder?\",\n      \"opcoes\": [\"Hmm... what do you recommend?\", \"I live on Maple Street.\", \"Good night!\"], \"correta\": 0,\n      \"falaSeguinte\": { \"falante\": \"lia\", \"emocao\": \"confusa\", \"trechos\": [\n        { \"en\": \"Hmm...\", \"pt\": \"Hum...\" }, { \"en\": \"what do you\", \"pt\": \"o que você\" }, { \"en\": \"recommend?\", \"pt\": \"recomenda?\" } ] } },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"feliz\", \"trechos\": [\n      { \"en\": \"Try our\", \"pt\": \"Experimente o nosso\" }, { \"en\": \"cinnamon latte.\", \"pt\": \"latte de canela.\" }, { \"en\": \"It's very popular!\", \"pt\": \"Ele é muito popular!\" } ] },\n    { \"tipo\": \"escuta\", \"termo\": \"cinnamon latte\", \"falante\": \"marcus\", \"audio\": \"cinnamon latte\",\n      \"pergunta\": \"Ouça e escolha o que o Marcus recomendou\", \"opcoes\": [\"chocolate milk\", \"cinnamon latte\", \"lemon tea\"], \"correta\": 1 },\n    { \"tipo\": \"fala\", \"falante\": \"lia\", \"emocao\": \"feliz\", \"trechos\": [\n      { \"en\": \"Sounds great!\", \"pt\": \"Parece ótimo!\" }, { \"en\": \"One cinnamon latte,\", \"pt\": \"Um latte de canela,\" }, { \"en\": \"please.\", \"pt\": \"por favor.\" } ] },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"neutra\", \"trechos\": [\n      { \"en\": \"That's\", \"pt\": \"São\" }, { \"en\": \"four dollars.\", \"pt\": \"quatro dólares.\" } ] },\n    { \"tipo\": \"completar\", \"termo\": \"here you are\", \"pergunta\": \"A Lia entrega o dinheiro. Complete a fala dela:\",\n      \"textoAntes\": \"Here you\", \"textoDepois\": \".\", \"respostas\": [\"are\"], \"dica\": \"Em português: \\\"Aqui está.\\\"\",\n      \"falaSeguinte\": { \"falante\": \"lia\", \"emocao\": \"feliz\", \"trechos\": [ { \"en\": \"Here you are.\", \"pt\": \"Aqui está.\" } ] } },\n    { \"tipo\": \"fala\", \"falante\": \"marcus\", \"emocao\": \"feliz\", \"trechos\": [\n      { \"en\": \"Thank you!\", \"pt\": \"Obrigado!\" }, { \"en\": \"Have a nice day,\", \"pt\": \"Tenha um ótimo dia,\" }, { \"en\": \"Lia!\", \"pt\": \"Lia!\" } ] }\n  ],\n  \"vocabulario\": [\n    { \"en\": \"neighborhood\", \"pt\": \"bairro\", \"reforco\": false },\n    { \"en\": \"recommend\", \"pt\": \"recomendar\", \"reforco\": false },\n    { \"en\": \"cinnamon latte\", \"pt\": \"latte de canela\", \"reforco\": false },\n    { \"en\": \"here you are\", \"pt\": \"aqui está\", \"reforco\": false }\n  ]\n}", new DateTime(2026, 11, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Base", "Pronta", 1, "O primeiro café na Maple Street", null });

            migrationBuilder.CreateIndex(
                name: "IX_Historias_TemaId_Origem_Situacao",
                table: "Historias",
                columns: new[] { "TemaId", "Origem", "Situacao" });

            migrationBuilder.CreateIndex(
                name: "IX_Historias_UsuarioId",
                table: "Historias",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Historias");
        }
    }
}
