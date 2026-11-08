using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Idioma.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaTentativasEPalavras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PalavrasDosUsuarios",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Termo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Traducao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VezesVista = table.Column<int>(type: "int", nullable: false),
                    VezesErrada = table.Column<int>(type: "int", nullable: false),
                    UltimaVez = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PalavrasDosUsuarios", x => new { x.UsuarioId, x.Termo });
                    table.ForeignKey(
                        name: "FK_PalavrasDosUsuarios_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tentativas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    HistoriaId = table.Column<int>(type: "int", nullable: false),
                    IniciadaEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcluidaEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Acertos = table.Column<int>(type: "int", nullable: false),
                    TotalDeInteracoes = table.Column<int>(type: "int", nullable: false),
                    XpGanho = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tentativas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tentativas_Historias_HistoriaId",
                        column: x => x.HistoriaId,
                        principalTable: "Historias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tentativas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RespostasDasTentativas",
                columns: table => new
                {
                    TentativaId = table.Column<int>(type: "int", nullable: false),
                    IndiceDoPasso = table.Column<int>(type: "int", nullable: false),
                    RespostaDada = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Correta = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespostasDasTentativas", x => new { x.TentativaId, x.IndiceDoPasso });
                    table.ForeignKey(
                        name: "FK_RespostasDasTentativas_Tentativas_TentativaId",
                        column: x => x.TentativaId,
                        principalTable: "Tentativas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tentativas_HistoriaId",
                table: "Tentativas",
                column: "HistoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tentativas_UsuarioId_ConcluidaEm",
                table: "Tentativas",
                columns: new[] { "UsuarioId", "ConcluidaEm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PalavrasDosUsuarios");

            migrationBuilder.DropTable(
                name: "RespostasDasTentativas");

            migrationBuilder.DropTable(
                name: "Tentativas");
        }
    }
}
