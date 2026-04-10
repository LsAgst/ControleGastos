using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ControleGastos.Api.Migrations
{
    /// <inheritdoc />
    public partial class DadosCompletosParaTestes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descricao", "Finalidade" },
                values: new object[,]
                {
                    { 1, "Alimentação", 1 },
                    { 2, "Transporte", 1 },
                    { 3, "Lazer", 1 },
                    { 4, "Saúde", 1 },
                    { 5, "Educação", 1 },
                    { 6, "Moradia", 1 },
                    { 7, "Vestuário", 1 },
                    { 8, "Salário", 0 },
                    { 9, "Investimentos", 0 },
                    { 10, "Freelance", 0 },
                    { 11, "Aluguel Recebido", 0 },
                    { 12, "Bônus", 0 },
                    { 13, "Diversos", 2 },
                    { 14, "Transferências", 2 },
                    { 15, "Ajustes", 2 }
                });

            migrationBuilder.InsertData(
                table: "Pessoas",
                columns: new[] { "Id", "Idade", "Nome" },
                values: new object[,]
                {
                    { 1, 30, "João Silva" },
                    { 2, 25, "Maria Santos" },
                    { 3, 45, "Pedro Oliveira" },
                    { 4, 28, "Ana Costa" },
                    { 5, 16, "Lucas Souza" },
                    { 6, 14, "Julia Almeida" },
                    { 7, 18, "Roberto Mendes" },
                    { 8, 17, "Carla Lima" }
                });

            migrationBuilder.InsertData(
                table: "Transacoes",
                columns: new[] { "Id", "CategoriaId", "Descricao", "PessoaId", "Tipo", "Valor" },
                values: new object[,]
                {
                    { 1, 8, "Salário Abril", 1, 1, 5000.00m },
                    { 2, 10, "Projeto Freelance - Site Empresa X", 1, 1, 1500.00m },
                    { 3, 12, "Bônus Anual", 1, 1, 3000.00m },
                    { 4, 8, "Salário Abril", 2, 1, 4500.00m },
                    { 5, 9, "Rendimento Tesouro Direto", 2, 1, 250.00m },
                    { 6, 8, "Salário Abril", 3, 1, 7500.00m },
                    { 7, 11, "Aluguel Apartamento Centro", 3, 1, 2200.00m },
                    { 8, 8, "Salário Abril", 4, 1, 3800.00m },
                    { 9, 10, "Consultoria TI", 4, 1, 2000.00m },
                    { 10, 8, "Estágio - Primeira Remuneração", 7, 1, 1200.00m },
                    { 11, 13, "Reembolso de despesas", 2, 1, 150.00m },
                    { 12, 14, "Transferência recebida", 4, 1, 500.00m },
                    { 13, 1, "Supermercado Atacadão", 1, 0, 450.00m },
                    { 14, 2, "Uber para trabalho", 1, 0, 35.50m },
                    { 15, 6, "Conta de luz", 1, 0, 180.00m },
                    { 16, 4, "Academia mensal", 1, 0, 99.90m },
                    { 17, 3, "Cinema com família", 2, 0, 120.00m },
                    { 18, 4, "Farmácia - Medicamentos", 2, 0, 85.00m },
                    { 19, 1, "Feira orgânica", 2, 0, 150.00m },
                    { 20, 5, "Curso Udemy - Python Avançado", 3, 0, 299.90m },
                    { 21, 1, "Restaurante Japonês", 3, 0, 280.00m },
                    { 22, 2, "Gasolina Posto Shell", 3, 0, 250.00m },
                    { 23, 6, "Aluguel mensal", 4, 0, 1500.00m },
                    { 24, 7, "Roupa nova para trabalho", 4, 0, 350.00m },
                    { 25, 6, "Internet fibra", 7, 0, 120.00m },
                    { 26, 1, "Lanche na escola", 5, 0, 15.00m },
                    { 27, 2, "Passagem ônibus", 5, 0, 8.50m },
                    { 28, 5, "Material escolar", 5, 0, 85.00m },
                    { 29, 3, "Pizza com amigos", 5, 0, 45.00m },
                    { 30, 1, "Sorvete", 6, 0, 12.00m },
                    { 31, 5, "Caderno universitário", 6, 0, 25.00m },
                    { 32, 7, "Tênis esportivo", 6, 0, 180.00m },
                    { 33, 1, "Lanche McDonald's", 8, 0, 28.00m },
                    { 34, 3, "Ingresso parque", 8, 0, 65.00m },
                    { 35, 15, "Ajuste de saldo", 1, 0, 50.00m },
                    { 36, 14, "Transferência enviada", 3, 0, 200.00m },
                    { 37, 13, "Diversas pequenas despesas", 5, 0, 75.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Transacoes",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Pessoas",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
