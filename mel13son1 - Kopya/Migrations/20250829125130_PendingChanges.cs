using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mel13.Migrations
{
    /// <inheritdoc />
    public partial class PendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 1,
                column: "CategoryName",
                value: "Kırtasiye");

            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 2,
                column: "CategoryName",
                value: "Yiyecek");

            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 3,
                column: "CategoryName",
                value: "İçecek");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 1,
                column: "CategoryName",
                value: "Bilgisayar");

            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 2,
                column: "CategoryName",
                value: "Telefon");

            migrationBuilder.UpdateData(
                table: "ProductCats",
                keyColumn: "ProductCatId",
                keyValue: 3,
                column: "CategoryName",
                value: "Aksesuar");
        }
    }
}
