using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartCart.Migrations
{
    /// <inheritdoc />
    public partial class ProdutoPrecoUnidadePadraoCategoriaPadraoDescricao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Preco",
                table: "Produto",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "CategoriaAux",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "CategoriaAux",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Frutas, legumes, tomates e verduras frescas", "Hortifruti" },
                    { 2, "Cortes bovinos como patinho, aves, suínos e carnes para hambúrguer", "Açougue" },
                    { 3, "Queijos, embutidos, leites, manteigas e iogurtes", "Frios e Laticínios" },
                    { 4, "Pães, bolos, doces e salgados", "Padaria e Confeitaria" },
                    { 5, "Pratos prontos, empanados, sorvetes e polpas", "Congelados" },
                    { 6, "Arroz, feijão, óleo, farinhas e massas", "Mercearia Básica" },
                    { 7, "Biscoitos, chocolates, açúcares e sobremesas", "Mercearia Doce" },
                    { 8, "Extratos, temperos, maionese e azeites", "Molhos e Condimentos" },
                    { 9, "Águas, sucos, refrigerantes e chás", "Bebidas" },
                    { 10, "Cervejas, vinhos e destilados", "Bebidas Alcoólicas" },
                    { 11, "Sabonetes, shampoos, desodorantes e cremes", "Higiene Pessoal" },
                    { 12, "Detergentes, desinfetantes, sabão em pó e utilidades", "Limpeza" },
                    { 13, "Rações e itens para animais de estimação", "Pet Shop" }
                });

            migrationBuilder.InsertData(
                table: "UnidadeAux",
                columns: new[] { "Id", "Abreviacao", "Nome" },
                values: new object[,]
                {
                    { 1, "UN", "Unidade" },
                    { 2, "PC", "Pacote" },
                    { 3, "CX", "Caixa" },
                    { 4, "DZ", "Dúzia" },
                    { 5, "BD", "Bandeja" },
                    { 6, "LT", "Lata" },
                    { 7, "KG", "Quilograma" },
                    { 8, "GR", "Grama" },
                    { 9, "L", "Litro" },
                    { 10, "ML", "Mililitro" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CategoriaAux",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "UnidadeAux",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "Preco",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "CategoriaAux");
        }
    }
}
