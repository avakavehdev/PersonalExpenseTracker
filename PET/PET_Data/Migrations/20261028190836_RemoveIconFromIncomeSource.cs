using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PET_Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIconFromIncomeSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Icon",
                table: "IncomeSources");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "IncomeSources",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
