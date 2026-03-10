using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaptopPC.Migrations
{
    /// <inheritdoc />
    public partial class RenameTable_Order_And_OrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppOrderItems_AppOrders_OrderId",
                table: "AppOrderItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppOrders",
                table: "AppOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppOrderItems",
                table: "AppOrderItems");

            migrationBuilder.RenameTable(
                name: "AppOrders",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "AppOrderItems",
                newName: "OrderItems");

            migrationBuilder.RenameIndex(
                name: "IX_AppOrderItems_OrderId",
                table: "OrderItems",
                newName: "IX_OrderItems_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "AppOrders");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                newName: "AppOrderItems");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_OrderId",
                table: "AppOrderItems",
                newName: "IX_AppOrderItems_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppOrders",
                table: "AppOrders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppOrderItems",
                table: "AppOrderItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppOrderItems_AppOrders_OrderId",
                table: "AppOrderItems",
                column: "OrderId",
                principalTable: "AppOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
