using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mel13.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ürün ve stok başlangıcı ekle
            migrationBuilder.Sql(@"
                -- Ürün ekle
                SET IDENTITY_INSERT Products ON;
                IF NOT EXISTS (SELECT 1 FROM Products WHERE Id = 1)
                BEGIN
                    INSERT INTO Products (Id, Name)
                    VALUES (1, 'Ürün A');
                END
                SET IDENTITY_INSERT Products OFF;

                -- Başlangıç stok hareketi (10 giriş)
                INSERT INTO StocksRow (ProductId, StockIn, StockOut, ProcessDate, ProcessType, Note, CreatedBy)
                VALUES (1, 10, 0, GETDATE(), 'Test Girişi', 'Demo için başlangıç', 'System');
            ");
        }
       

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Demo verilerini sil
            migrationBuilder.Sql(@"
                DELETE FROM StocksRow WHERE ProductId = 1;
                DELETE FROM Products WHERE Id = 1;
            ");
        }
    }
}
