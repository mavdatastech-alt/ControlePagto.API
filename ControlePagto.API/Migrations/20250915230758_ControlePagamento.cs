using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControlePagto.API.Migrations
{
    /// <inheritdoc />
    public partial class ControlePagamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ControlePagamentos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteCpf = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    ClienteNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NumeroPedido = table.Column<long>(type: "bigint", nullable: false),
                    DataPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValorPedido = table.Column<double>(type: "float", nullable: false),
                    ValorPagamento = table.Column<double>(type: "float", nullable: false),
                    NotificacaoPagamento = table.Column<bool>(type: "bit", nullable: false),
                    AutenticidadePagamento = table.Column<bool>(type: "bit", nullable: false),
                    ValidadePagamento = table.Column<bool>(type: "bit", nullable: false),
                    StatusPedido = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StatusDescricao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlePagamentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificacoesClientes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteCpf = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClienteNome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumeroPedido = table.Column<long>(type: "bigint", nullable: false),
                    DataPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValorPagamento = table.Column<double>(type: "float", nullable: false),
                    StatusPedido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusDescricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClienteMensagem = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificacoesClientes", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ControlePagamentos");

            migrationBuilder.DropTable(
                name: "NotificacoesClientes");
        }
    }
}
