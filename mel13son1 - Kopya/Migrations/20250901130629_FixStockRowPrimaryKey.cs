using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mel13.Migrations
{
    /// <inheritdoc />
    public partial class FixStockRowPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "STOCKS_ROW");

            migrationBuilder.CreateTable(
                name: "StocksRow",
                columns: table => new
                {
                    StocksRowId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    StockIn = table.Column<float>(type: "real", nullable: false),
                    StockOut = table.Column<float>(type: "real", nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StocksRow", x => x.StocksRowId);
                    table.ForeignKey(
                        name: "FK_StocksRow_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StocksRow_ProductId",
                table: "StocksRow",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StocksRow");

            migrationBuilder.CreateTable(
                name: "STOCKS_ROW",
                columns: table => new
                {
                    STOCKS_ROW_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PROCESS_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STOCK_IN = table.Column<double>(type: "float", nullable: false),
                    STOCK_OUT = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STOCKS_ROW", x => x.STOCKS_ROW_ID);
                    table.ForeignKey(
                        name: "FK_STOCKS_ROW_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_STOCKS_ROW_ProductId",
                table: "STOCKS_ROW",
                column: "ProductId");
        }
    }
}
