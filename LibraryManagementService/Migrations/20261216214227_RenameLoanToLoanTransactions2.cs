using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementService.Migrations;

/// <inheritdoc />
public partial class _20261216214227_RenameLoanToLoanTransactions2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Loans_AspNetUsers_UserId",
            table: "Loans");

        migrationBuilder.DropForeignKey(
            name: "FK_Loans_Books_BookId",
            table: "Loans");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Loans",
            table: "Loans");

        migrationBuilder.RenameTable(
            name: "Loans",
            newName: "LoanTransactions");

        migrationBuilder.RenameIndex(
            name: "IX_Loans_UserId",
            table: "LoanTransactions",
            newName: "IX_LoanTransactions_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_Loans_BookId",
            table: "LoanTransactions",
            newName: "IX_LoanTransactions_BookId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_LoanTransactions",
            table: "LoanTransactions",
            column: "Id");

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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_AspNetUsers_UserId",
            table: "LoanTransactions");

        migrationBuilder.DropForeignKey(
            name: "FK_LoanTransactions_Books_BookId",
            table: "LoanTransactions");

        migrationBuilder.DropPrimaryKey(
            name: "PK_LoanTransactions",
            table: "LoanTransactions");

        migrationBuilder.RenameTable(
            name: "LoanTransactions",
            newName: "Loans");

        migrationBuilder.RenameIndex(
            name: "IX_LoanTransactions_UserId",
            table: "Loans",
            newName: "IX_Loans_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_LoanTransactions_BookId",
            table: "Loans",
            newName: "IX_Loans_BookId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Loans",
            table: "Loans",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Loans_AspNetUsers_UserId",
            table: "Loans",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Loans_Books_BookId",
            table: "Loans",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
