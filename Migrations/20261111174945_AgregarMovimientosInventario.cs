using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaMVC.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMovimientosInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movimiento_Inventario",
                columns: table => new
                {
                    Movimiento_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Producto_Id = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Stock_Anterior = table.Column<int>(type: "int", nullable: false),
                    Stock_Nuevo = table.Column<int>(type: "int", nullable: false),
                    Nota = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Pedido_Id = table.Column<int>(type: "int", nullable: true),
                    Usuario_Id = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimiento_Inventario", x => x.Movimiento_Id);
                    table.CheckConstraint("CK_Movimiento_Inventario_Cantidad", "[Cantidad] > 0");
                    table.CheckConstraint("CK_Movimiento_Inventario_Stock", "[Stock_Nuevo] >= 0");
                    table.CheckConstraint("CK_Movimiento_Inventario_Tipo", "[Tipo] IN ('Entrada', 'Salida', 'Venta')");
                    table.ForeignKey(
                        name: "FK_Movimiento_Inventario_Pedido",
                        column: x => x.Pedido_Id,
                        principalTable: "Pedido",
                        principalColumn: "Pedido_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimiento_Inventario_Productos",
                        column: x => x.Producto_Id,
                        principalTable: "Productos",
                        principalColumn: "Producto_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimiento_Inventario_Usuarios",
                        column: x => x.Usuario_Id,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_Inventario_Pedido_Id",
                table: "Movimiento_Inventario",
                column: "Pedido_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_Inventario_Producto_Id_Fecha",
                table: "Movimiento_Inventario",
                columns: new[] { "Producto_Id", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_Inventario_Usuario_Id",
                table: "Movimiento_Inventario",
                column: "Usuario_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movimiento_Inventario");
        }
    }
}
