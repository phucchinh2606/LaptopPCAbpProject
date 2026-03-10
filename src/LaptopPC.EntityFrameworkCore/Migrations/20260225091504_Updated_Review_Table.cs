using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaptopPC.Migrations
{
    /// <inheritdoc />
    public partial class Updated_Review_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppProductReviews_AbpUsers_UserId",
                table: "AppProductReviews");

            migrationBuilder.DropForeignKey(
                name: "FK_AppProductReviews_Products_ProductId",
                table: "AppProductReviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppProductReviews",
                table: "AppProductReviews");

            migrationBuilder.RenameTable(
                name: "AppProductReviews",
                newName: "Reviews");

            migrationBuilder.RenameIndex(
                name: "IX_AppProductReviews_UserId",
                table: "Reviews",
                newName: "IX_Reviews_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AppProductReviews_ProductId",
                table: "Reviews",
                newName: "IX_Reviews_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_AbpUsers_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Products_ProductId",
                table: "Reviews",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_AbpUsers_UserId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Products_ProductId",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews");

            migrationBuilder.RenameTable(
                name: "Reviews",
                newName: "AppProductReviews");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_UserId",
                table: "AppProductReviews",
                newName: "IX_AppProductReviews_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_ProductId",
                table: "AppProductReviews",
                newName: "IX_AppProductReviews_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppProductReviews",
                table: "AppProductReviews",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppProductReviews_AbpUsers_UserId",
                table: "AppProductReviews",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppProductReviews_Products_ProductId",
                table: "AppProductReviews",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
