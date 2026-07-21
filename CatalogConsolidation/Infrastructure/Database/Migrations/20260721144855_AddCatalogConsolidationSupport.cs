using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogConsolidation.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogConsolidationSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SellerProductId",
                table: "SellerProduct",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "ConsolidationKey",
                table: "Product",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerProduct_ProductId",
                table: "SellerProduct",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SellerProduct_SellerName_ProductId",
                table: "SellerProduct",
                columns: new[] { "SellerName", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_ConsolidationKey",
                table: "Product",
                column: "ConsolidationKey",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellerProduct_Product_ProductId",
                table: "SellerProduct");

            migrationBuilder.DropIndex(
                name: "IX_SellerProduct_ProductId",
                table: "SellerProduct");

            migrationBuilder.DropIndex(
                name: "IX_SellerProduct_SellerName_ProductId",
                table: "SellerProduct");

            migrationBuilder.DropIndex(
                name: "IX_Product_ConsolidationKey",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "ConsolidationKey",
                table: "Product");

            migrationBuilder.AlterColumn<int>(
                name: "SellerProductId",
                table: "SellerProduct",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");
        }
    }
}
