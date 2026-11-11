using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaMVC.Migrations
{
    /// <inheritdoc />
    public partial class CategoriasAgricolas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 1,
                column: "Nombre",
                value: "Abonos y fertilizantes");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 2,
                column: "Nombre",
                value: "Agroquímicos");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 3,
                column: "Nombre",
                value: "Cosecha");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 4,
                column: "Nombre",
                value: "Herramientas");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 5,
                column: "Nombre",
                value: "Alimento animal");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 6,
                column: "Nombre",
                value: "Veterinaria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 1,
                column: "Nombre",
                value: "Electrónica");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 2,
                column: "Nombre",
                value: "Línea Blanca");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 3,
                column: "Nombre",
                value: "Computación");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 4,
                column: "Nombre",
                value: "Hogar");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 5,
                column: "Nombre",
                value: "Herramientas");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Categoria_Id",
                keyValue: 6,
                column: "Nombre",
                value: "Otros");
        }
    }
}
