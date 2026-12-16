using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PET_Data.Migrations
{
    /// <inheritdoc />
    public partial class refactoredExpense_UserModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_IncomeSources_IncomeSourceId",
                table: "Incomes");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Incomes",
                table: "Incomes");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_IncomeSourceId",
                table: "Incomes");

            migrationBuilder.RenameTable(
                name: "Incomes",
                newName: "IncomeEntries");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "MonthDescriptions",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "MonthDescriptions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "IncomeSources",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "IncomeSources",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_IncomeEntries",
                table: "IncomeEntries",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(64)", maxLength: 64, nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FailedLoginCount = table.Column<int>(type: "int", nullable: false),
                    LockoutEndUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseCategories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExpenseRows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReferenceMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseRows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseRows_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedByIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCells",
                columns: table => new
                {
                    RowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsRemovableExpense = table.Column<bool>(type: "bit", nullable: true),
                    IsFixedExpense = table.Column<bool>(type: "bit", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCells", x => new { x.RowId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_ExpenseCells_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpenseCells_ExpenseRows_RowId",
                        column: x => x.RowId,
                        principalTable: "ExpenseRows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonthDescriptions_UserId_Year_Month",
                table: "MonthDescriptions",
                columns: new[] { "UserId", "Year", "Month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncomeSources_UserId_Name",
                table: "IncomeSources",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncomeSources_UserId_SortOrder",
                table: "IncomeSources",
                columns: new[] { "UserId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncomeEntries_IncomeSourceId_ReferenceMonth",
                table: "IncomeEntries",
                columns: new[] { "IncomeSourceId", "ReferenceMonth" });

            migrationBuilder.CreateIndex(
                name: "IX_IncomeEntries_ReferenceMonth",
                table: "IncomeEntries",
                column: "ReferenceMonth");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_UserId_Name",
                table: "ExpenseCategories",
                columns: new[] { "UserId", "Name" },
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_UserId_SortOrder",
                table: "ExpenseCategories",
                columns: new[] { "UserId", "SortOrder" },
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCells_CategoryId",
                table: "ExpenseCells",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCells_Date",
                table: "ExpenseCells",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseRows_UserId_ReferenceMonth",
                table: "ExpenseRows",
                columns: new[] { "UserId", "ReferenceMonth" });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_IncomeEntries_IncomeSources_IncomeSourceId",
                table: "IncomeEntries",
                column: "IncomeSourceId",
                principalTable: "IncomeSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IncomeSources_Users_UserId",
                table: "IncomeSources",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MonthDescriptions_Users_UserId",
                table: "MonthDescriptions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncomeEntries_IncomeSources_IncomeSourceId",
                table: "IncomeEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_IncomeSources_Users_UserId",
                table: "IncomeSources");

            migrationBuilder.DropForeignKey(
                name: "FK_MonthDescriptions_Users_UserId",
                table: "MonthDescriptions");

            migrationBuilder.DropTable(
                name: "ExpenseCells");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "ExpenseCategories");

            migrationBuilder.DropTable(
                name: "ExpenseRows");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_MonthDescriptions_UserId_Year_Month",
                table: "MonthDescriptions");

            migrationBuilder.DropIndex(
                name: "IX_IncomeSources_UserId_Name",
                table: "IncomeSources");

            migrationBuilder.DropIndex(
                name: "IX_IncomeSources_UserId_SortOrder",
                table: "IncomeSources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IncomeEntries",
                table: "IncomeEntries");

            migrationBuilder.DropIndex(
                name: "IX_IncomeEntries_IncomeSourceId_ReferenceMonth",
                table: "IncomeEntries");

            migrationBuilder.DropIndex(
                name: "IX_IncomeEntries_ReferenceMonth",
                table: "IncomeEntries");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MonthDescriptions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "IncomeSources");

            migrationBuilder.RenameTable(
                name: "IncomeEntries",
                newName: "Incomes");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "MonthDescriptions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "IncomeSources",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(60)",
                oldMaxLength: 60);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Incomes",
                table: "Incomes",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BeveragesPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BooksPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ClothingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoffeeOutPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoursesPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EatingOutPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FixedExpensesPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FoodPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HomePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MiscellaneousPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MissedClassesPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReferenceMonth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_IncomeSourceId",
                table: "Incomes",
                column: "IncomeSourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_IncomeSources_IncomeSourceId",
                table: "Incomes",
                column: "IncomeSourceId",
                principalTable: "IncomeSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
