using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogConsolidation.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogConsolidationSupport2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct");

            migrationBuilder.AddForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct");

            migrationBuilder.AddForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
