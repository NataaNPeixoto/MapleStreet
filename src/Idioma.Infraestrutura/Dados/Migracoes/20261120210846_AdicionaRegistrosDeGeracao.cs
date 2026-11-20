using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Idioma.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaRegistrosDeGeracao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrosDeGeracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemaId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    NumeroDaTentativa = table.Column<int>(type: "int", nullable: false),
                    Sucesso = table.Column<bool>(type: "bit", nullable: false),
                    Erros = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    DuracaoEmMs = table.Column<int>(type: "int", nullable: false),
                    HistoriaId = table.Column<int>(type: "int", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosDeGeracao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosDeGeracao_Historias_HistoriaId",
                        column: x => x.HistoriaId,
                        principalTable: "Historias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrosDeGeracao_Temas_TemaId",
                        column: x => x.TemaId,
                        principalTable: "Temas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistrosDeGeracao_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosDeGeracao_HistoriaId",
                table: "RegistrosDeGeracao",
                column: "HistoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosDeGeracao_TemaId_CriadoEm",
                table: "RegistrosDeGeracao",
                columns: new[] { "TemaId", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosDeGeracao_UsuarioId",
                table: "RegistrosDeGeracao",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrosDeGeracao");
        }
    }
}
