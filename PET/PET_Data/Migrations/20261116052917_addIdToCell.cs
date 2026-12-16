using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PET_Data.Migrations
{
    /// <inheritdoc />
    public partial class addIdToCell : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ExpenseCells",
                table: "ExpenseCells");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "ExpenseCells",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExpenseCells",
                table: "ExpenseCells",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCells_RowId",
                table: "ExpenseCells",
                column: "RowId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ExpenseCells",
                table: "ExpenseCells");

            migrationBuilder.DropIndex(
                name: "IX_ExpenseCells_RowId",
                table: "ExpenseCells");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ExpenseCells");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExpenseCells",
                table: "ExpenseCells",
                columns: new[] { "RowId", "CategoryId" });
        }
    }
}
