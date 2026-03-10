using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LaptopPC.Migrations
{
    /// <inheritdoc />
    public partial class AddEditCountToReview9x99 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EditCount",
                table: "Reviews",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EditCount",
                table: "Reviews");
        }
    }
}
