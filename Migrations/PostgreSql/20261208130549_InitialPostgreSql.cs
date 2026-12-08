using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TiendaMVC.Migrations.PostgreSql
{
    /// <inheritdoc />
    public partial class InitialPostgreSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estado",
                columns: table => new
                {
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado", x => x.Estado_Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Categoria_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Categoria_Id);
                    table.ForeignKey(
                        name: "FK_Categorias_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Descuento",
                columns: table => new
                {
                    Descuento_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Porcentaje = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Descuento", x => x.Descuento_Id);
                    table.ForeignKey(
                        name: "FK_Descuento_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Rol_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Rol_Id);
                    table.ForeignKey(
                        name: "FK_Rol_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Usuario_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Usuario_Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Producto_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Categoria_Id = table.Column<int>(type: "integer", nullable: false),
                    Unidad = table.Column<string>(type: "text", nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Impuesto = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    Stock_Minimo = table.Column<int>(type: "integer", nullable: false),
                    Ubicacion = table.Column<string>(type: "text", nullable: true),
                    Imagen = table.Column<string>(type: "text", nullable: true),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Producto_Id);
                    table.ForeignKey(
                        name: "FK_Productos_Categorias",
                        column: x => x.Categoria_Id,
                        principalTable: "Categorias",
                        principalColumn: "Categoria_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productos_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    Cliente_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Cedula = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Zona = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Direccion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Contacto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Correo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Limite_Credito = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Dias_Credito = table.Column<int>(type: "integer", nullable: false),
                    Descuento_Id = table.Column<int>(type: "integer", nullable: true),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.Cliente_Id);
                    table.ForeignKey(
                        name: "FK_Cliente_Descuento",
                        column: x => x.Descuento_Id,
                        principalTable: "Descuento",
                        principalColumn: "Descuento_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cliente_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_Rol_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Rol",
                        principalColumn: "Rol_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_Usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_Usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioRol",
                columns: table => new
                {
                    Usuario_Id = table.Column<int>(type: "integer", nullable: false),
                    Rol_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioRol", x => new { x.Usuario_Id, x.Rol_Id });
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Rol_Rol_Id",
                        column: x => x.Rol_Id,
                        principalTable: "Rol",
                        principalColumn: "Rol_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Usuarios_Usuario_Id",
                        column: x => x.Usuario_Id,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pedido",
                columns: table => new
                {
                    Pedido_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Cliente_Id = table.Column<int>(type: "integer", nullable: false),
                    Usuario_Id = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Impuestos = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedido", x => x.Pedido_Id);
                    table.ForeignKey(
                        name: "FK_Pedido_Cliente",
                        column: x => x.Cliente_Id,
                        principalTable: "Cliente",
                        principalColumn: "Cliente_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pedido_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pedido_Usuarios",
                        column: x => x.Usuario_Id,
                        principalTable: "Usuarios",
                        principalColumn: "Usuario_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Detalle_Pedido",
                columns: table => new
                {
                    Detalle_Pedido_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Pedido_Id = table.Column<int>(type: "integer", nullable: false),
                    Producto_Id = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    Precio_Unidad = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Descuento_Id = table.Column<int>(type: "integer", nullable: true),
                    Porcentaje_Impuesto = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Estado_Id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Detalle_Pedido", x => x.Detalle_Pedido_Id);
                    table.ForeignKey(
                        name: "FK_Detalle_Pedido_Descuento",
                        column: x => x.Descuento_Id,
                        principalTable: "Descuento",
                        principalColumn: "Descuento_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detalle_Pedido_Estado",
                        column: x => x.Estado_Id,
                        principalTable: "Estado",
                        principalColumn: "Estado_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detalle_Pedido_Pedido",
                        column: x => x.Pedido_Id,
                        principalTable: "Pedido",
                        principalColumn: "Pedido_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Detalle_Pedido_Productos",
                        column: x => x.Producto_Id,
                        principalTable: "Productos",
                        principalColumn: "Producto_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Movimiento_Inventario",
                columns: table => new
                {
                    Movimiento_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Producto_Id = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    Stock_Anterior = table.Column<int>(type: "integer", nullable: false),
                    Stock_Nuevo = table.Column<int>(type: "integer", nullable: false),
                    Nota = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Pedido_Id = table.Column<int>(type: "integer", nullable: true),
                    Usuario_Id = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimiento_Inventario", x => x.Movimiento_Id);
                    table.CheckConstraint("CK_Movimiento_Inventario_Cantidad", "\"Cantidad\" > 0");
                    table.CheckConstraint("CK_Movimiento_Inventario_Stock", "\"Stock_Nuevo\" >= 0");
                    table.CheckConstraint("CK_Movimiento_Inventario_Tipo", "\"Tipo\" IN ('Entrada', 'Salida', 'Venta')");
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

            migrationBuilder.InsertData(
                table: "Estado",
                columns: new[] { "Estado_Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Activo" },
                    { 2, "Archivado" }
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Categoria_Id", "Estado_Id", "Nombre" },
                values: new object[,]
                {
                    { 1, 1, "Abonos y fertilizantes" },
                    { 2, 1, "Agroquímicos" },
                    { 3, 1, "Cosecha" },
                    { 4, 1, "Herramientas" },
                    { 5, 1, "Alimento animal" },
                    { 6, 1, "Veterinaria" }
                });

            migrationBuilder.InsertData(
                table: "Descuento",
                columns: new[] { "Descuento_Id", "Estado_Id", "Nombre", "Porcentaje" },
                values: new object[,]
                {
                    { 1, 1, "Sin descuento", 0m },
                    { 2, 1, "Básico", 5m },
                    { 3, 1, "Intermedio", 10m },
                    { 4, 1, "Premium", 15m }
                });

            migrationBuilder.InsertData(
                table: "Rol",
                columns: new[] { "Rol_Id", "ConcurrencyStamp", "Estado_Id", "Nombre", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "rol-admin", 1, "Administrador", "ADMINISTRADOR" },
                    { 2, "rol-ventas", 1, "Ventas", "VENTAS" },
                    { 3, "rol-operaciones", 1, "Operaciones", "OPERACIONES" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Estado_Id",
                table: "Categorias",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Cedula",
                table: "Cliente",
                column: "Cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Descuento_Id",
                table: "Cliente",
                column: "Descuento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Estado_Id",
                table: "Cliente",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Descuento_Estado_Id",
                table: "Descuento",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pedido_Descuento_Id",
                table: "Detalle_Pedido",
                column: "Descuento_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pedido_Estado_Id",
                table: "Detalle_Pedido",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pedido_Pedido_Id",
                table: "Detalle_Pedido",
                column: "Pedido_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pedido_Producto_Id",
                table: "Detalle_Pedido",
                column: "Producto_Id");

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

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_Cliente_Id",
                table: "Pedido",
                column: "Cliente_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_Estado_Id",
                table: "Pedido",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_Usuario_Id",
                table: "Pedido",
                column: "Usuario_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Categoria_Id",
                table: "Productos",
                column: "Categoria_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Codigo",
                table: "Productos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Estado_Id",
                table: "Productos",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Estado_Id",
                table: "Rol",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Rol",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_Rol_Id",
                table: "UsuarioRol",
                column: "Rol_Id");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Usuarios",
                column: "NormalizedEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Estado_Id",
                table: "Usuarios",
                column: "Estado_Id");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Usuarios",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Detalle_Pedido");

            migrationBuilder.DropTable(
                name: "Movimiento_Inventario");

            migrationBuilder.DropTable(
                name: "UsuarioRol");

            migrationBuilder.DropTable(
                name: "Pedido");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Descuento");

            migrationBuilder.DropTable(
                name: "Estado");
        }
    }
}
