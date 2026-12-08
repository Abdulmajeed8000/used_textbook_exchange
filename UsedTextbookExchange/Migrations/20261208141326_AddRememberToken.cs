using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsedTextbookExchange.Migrations
{
    /// <inheritdoc />
    public partial class AddRememberToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RememberToken",
                table: "Seller",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RememberToken",
                table: "Seller");
        }
    }
}
