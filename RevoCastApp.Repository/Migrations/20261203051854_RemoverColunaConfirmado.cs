using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevoCastApp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class RemoverColunaConfirmado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsoDeEquipamento_Episodio_EpisodioId",
                table: "UsoDeEquipamento");

            migrationBuilder.DropIndex(
                name: "IX_UsoDeEquipamento_EpisodioId",
                table: "UsoDeEquipamento");

            migrationBuilder.DropColumn(
                name: "EpisodioId",
                table: "UsoDeEquipamento");

            migrationBuilder.DropColumn(
                name: "confirmado",
                table: "ParticipacaoDoConvidado");

            migrationBuilder.DropColumn(
                name: "tema_abordado",
                table: "ParticipacaoDoConvidado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EpisodioId",
                table: "UsoDeEquipamento",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "confirmado",
                table: "ParticipacaoDoConvidado",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "tema_abordado",
                table: "ParticipacaoDoConvidado",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UsoDeEquipamento_EpisodioId",
                table: "UsoDeEquipamento",
                column: "EpisodioId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsoDeEquipamento_Episodio_EpisodioId",
                table: "UsoDeEquipamento",
                column: "EpisodioId",
                principalTable: "Episodio",
                principalColumn: "Id");
        }
    }
}
