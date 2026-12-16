using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PET_Data.Migrations
{
    /// <inheritdoc />
    public partial class updatemodels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "IsFixedExpense",
                table: "Categories");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Incomes",
                newName: "ReferenceMonth");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Expenses",
                newName: "ReferenceMonth");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReferenceMonth",
                table: "Incomes",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "ReferenceMonth",
                table: "Expenses",
                newName: "Date");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Expenses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsFixedExpense",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
