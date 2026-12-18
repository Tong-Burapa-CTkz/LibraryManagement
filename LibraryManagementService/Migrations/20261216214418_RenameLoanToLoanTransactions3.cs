using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementService.Migrations;

/// <inheritdoc />
public partial class _20261216214418_RenameLoanToLoanTransactions3 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_UserId",
            table: "LoanTransactions");

        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_Books_BookId",
            table: "LoanTransactions");

        migrationBuilder.AddColumn<string>(
            name: "AppUserId",
            table: "LoanTransactions",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_LoanTransactions_AppUserId",
            table: "LoanTransactions",
            column: "AppUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_AppUserId",
            table: "LoanTransactions",
            column: "AppUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_UserId",
            table: "LoanTransactions",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_LoanTransactions_Books_BookId",
            table: "LoanTransactions",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_AppUserId",
            table: "LoanTransactions");

        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_UserId",
            table: "LoanTransactions");

        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_Books_BookId",
            table: "LoanTransactions");

        migrationBuilder.DropIndex(
            name: "IX_LoanTransactions_AppUserId",
            table: "LoanTransactions");

        migrationBuilder.DropColumn(
            name: "AppUserId",
            table: "LoanTransactions");

        migrationBuilder.AddForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_UserId",
            table: "LoanTransactions",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_LoanTransactions_Books_BookId",
            table: "LoanTransactions",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
