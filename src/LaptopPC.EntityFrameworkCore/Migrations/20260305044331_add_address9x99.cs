using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaptopPC.Migrations
{
    /// <inheritdoc />
    public partial class add_address9x99 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_AbpUsers_UserId",
                table: "Addresses",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_AbpUsers_UserId",
                table: "Addresses");
        }
    }
}
