using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokedexApi.Migrations
{
    /// <inheritdoc />
    public partial class TreinadorPorUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Treinadores",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            // Treinadores já existentes passam a pertencer ao usuário padrão (ou ao primeiro usuário)
            migrationBuilder.Sql(
                "UPDATE Treinadores SET UsuarioId = COALESCE(" +
                "(SELECT Id FROM Usuarios WHERE Login = 'ash'), " +
                "(SELECT MIN(Id) FROM Usuarios), 0);");

            migrationBuilder.CreateIndex(
                name: "IX_Treinadores_UsuarioId",
                table: "Treinadores",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Treinadores_Usuarios_UsuarioId",
                table: "Treinadores",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Treinadores_Usuarios_UsuarioId",
                table: "Treinadores");

            migrationBuilder.DropIndex(
                name: "IX_Treinadores_UsuarioId",
                table: "Treinadores");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Treinadores");
        }
    }
}
