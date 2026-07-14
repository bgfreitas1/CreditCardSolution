using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanArchitecture.InfraStructure.Migrations
{
    /// <inheritdoc />
    public partial class adicionar_coluna_ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DataCadastro",
                table: "Categoria",
                newName: "Dat_Cadastro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Dat_Cadastro",
                table: "Categoria",
                newName: "DataCadastro");
        }
    }
}
