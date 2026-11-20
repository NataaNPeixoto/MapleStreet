using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Idioma.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class RenomeiaVozEDefineVozes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renomeia a coluna de voz do Azure (abandonado) para "Voz" (do Kokoro) e sobrescreve
            // as vozes do elenco inteiro com as vozes Kokoro iniciais, uma por personagem.
            migrationBuilder.RenameColumn(
                name: "VozAzure",
                table: "Personagens",
                newName: "Voz");

            migrationBuilder.AlterColumn<string>(
                name: "Voz",
                table: "Personagens",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 1,
                column: "Voz",
                value: "af_heart");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 2,
                column: "Voz",
                value: "am_adam");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 3,
                column: "Voz",
                value: "af_sarah");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 4,
                column: "Voz",
                value: "af_sky");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 5,
                column: "Voz",
                value: "af_nicole");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 6,
                column: "Voz",
                value: "am_michael");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 7,
                column: "Voz",
                value: "am_eric");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 8,
                column: "Voz",
                value: "am_onyx");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 9,
                column: "Voz",
                value: "af_jessica");

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 10,
                column: "Voz",
                value: "af_kore");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 1,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 2,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 3,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 4,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 5,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 6,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 7,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 8,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 9,
                column: "Voz",
                value: null);

            migrationBuilder.UpdateData(
                table: "Personagens",
                keyColumn: "Id",
                keyValue: 10,
                column: "Voz",
                value: null);

            migrationBuilder.AlterColumn<string>(
                name: "Voz",
                table: "Personagens",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "Voz",
                table: "Personagens",
                newName: "VozAzure");
        }
    }
}
