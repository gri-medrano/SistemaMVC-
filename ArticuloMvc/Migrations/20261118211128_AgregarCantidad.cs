using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArticuloMvc.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCantidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Articulos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Articulos");
        }
    }
}
