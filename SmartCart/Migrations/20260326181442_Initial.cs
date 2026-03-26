using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCart.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriaAux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaAux", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListaCompra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descricao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecoTotalPrevisto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PrecoTotalFinal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaCompra", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnidadeAux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Abreviacao = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnidadeAux", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    UnidadeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Produto_CategoriaAux_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriaAux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Produto_UnidadeAux_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "UnidadeAux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ListaCompraItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListaCompraId = table.Column<int>(type: "int", nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    NomeProduto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantidade = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    UnidadeId = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comprado = table.Column<bool>(type: "bit", nullable: false),
                    PrecoUnitarioPrevisto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PrecoUnitarioPago = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    DataAdicionado = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCompra = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaCompraItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListaCompraItem_CategoriaAux_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriaAux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListaCompraItem_ListaCompra_ListaCompraId",
                        column: x => x.ListaCompraId,
                        principalTable: "ListaCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ListaCompraItem_Produto_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ListaCompraItem_UnidadeAux_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "UnidadeAux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompraItem_CategoriaId",
                table: "ListaCompraItem",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompraItem_ListaCompraId",
                table: "ListaCompraItem",
                column: "ListaCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompraItem_ProdutoId",
                table: "ListaCompraItem",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompraItem_UnidadeId",
                table: "ListaCompraItem",
                column: "UnidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompraItem_UniqueListaProduto",
                table: "ListaCompraItem",
                columns: new[] { "ListaCompraId", "ProdutoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produto_CategoriaId",
                table: "Produto",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Produto_UnidadeId",
                table: "Produto",
                column: "UnidadeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListaCompraItem");

            migrationBuilder.DropTable(
                name: "ListaCompra");

            migrationBuilder.DropTable(
                name: "Produto");

            migrationBuilder.DropTable(
                name: "CategoriaAux");

            migrationBuilder.DropTable(
                name: "UnidadeAux");
        }
    }
}
