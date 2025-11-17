using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EssenceFloww.Migrations
{
    /// <inheritdoc />
    public partial class Inicial_EssenceFloww : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DireccionEnvio",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaProximoPago",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreCompleto",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PlanSuscripcion",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PedidosBotellas",
                columns: table => new
                {
                    PedidoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerfumeId = table.Column<int>(type: "int", nullable: false),
                    FechaPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosBotellas", x => x.PedidoId);
                });

            migrationBuilder.CreateTable(
                name: "PerfilesOlfativos",
                columns: table => new
                {
                    PerfilId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FamiliaPreferida = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FamiliaNoDeseada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IntensidadDeseada = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilesOlfativos", x => x.PerfilId);
                    table.ForeignKey(
                        name: "FK_PerfilesOlfativos_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Perfumes",
                columns: table => new
                {
                    PerfumeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreFragancia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FamiliaOlfativa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NotaPrincipal = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StockMuestrasMl = table.Column<int>(type: "int", nullable: false),
                    StockBotellas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfumes", x => x.PerfumeId);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEnvios",
                columns: table => new
                {
                    EnvioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PerfumeId = table.Column<int>(type: "int", nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CalificacionCliente = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEnvios", x => x.EnvioId);
                    table.ForeignKey(
                        name: "FK_HistorialEnvios_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistorialEnvios_Perfumes_PerfumeId",
                        column: x => x.PerfumeId,
                        principalTable: "Perfumes",
                        principalColumn: "PerfumeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEnvios_PerfumeId",
                table: "HistorialEnvios",
                column: "PerfumeId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEnvios_UserId",
                table: "HistorialEnvios",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilesOlfativos_UserId",
                table: "PerfilesOlfativos",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorialEnvios");

            migrationBuilder.DropTable(
                name: "PedidosBotellas");

            migrationBuilder.DropTable(
                name: "PerfilesOlfativos");

            migrationBuilder.DropTable(
                name: "Perfumes");

            migrationBuilder.DropColumn(
                name: "DireccionEnvio",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FechaProximoPago",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NombreCompleto",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PlanSuscripcion",
                table: "AspNetUsers");
        }
    }
}
