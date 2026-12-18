using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementService.Migrations;

/// <inheritdoc />
public partial class _20261216225758_AddBorrowTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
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

        migrationBuilder.DropPrimaryKey(
            name: "PK_LoanTransactions",
            table: "LoanTransactions");

        migrationBuilder.DropIndex(
            name: "IX_LoanTransactions_BookId",
            table: "LoanTransactions");

        migrationBuilder.DropColumn(
            name: "BookId",
            table: "LoanTransactions");

        migrationBuilder.DropColumn(
            name: "ReturnedAt",
            table: "LoanTransactions");

        migrationBuilder.RenameTable(
            name: "LoanTransactions",
            newName: "BorrowTransactions");

        migrationBuilder.RenameIndex(
            name: "IX_LoanTransactions_UserId",
            table: "BorrowTransactions",
            newName: "IX_BorrowTransactions_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_LoanTransactions_AppUserId",
            table: "BorrowTransactions",
            newName: "IX_BorrowTransactions_AppUserId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_BorrowTransactions",
            table: "BorrowTransactions",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "BorrowDetails",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BorrowTransactionId = table.Column<int>(type: "int", nullable: false),
                BookId = table.Column<int>(type: "int", nullable: false),
                ReturnedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BorrowDetails", x => x.Id);
                table.ForeignKey(
                    name: "FK_BorrowDetails_Books_BookId",
                    column: x => x.BookId,
                    principalTable: "Books",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BorrowDetails_BorrowTransactions_BorrowTransactionId",
                    column: x => x.BorrowTransactionId,
                    principalTable: "BorrowTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BorrowDetails_BookId",
            table: "BorrowDetails",
            column: "BookId");

        migrationBuilder.CreateIndex(
            name: "IX_BorrowDetails_BorrowTransactionId",
            table: "BorrowDetails",
            column: "BorrowTransactionId");

        migrationBuilder.AddForeignKey(
            name: "FK_BorrowTransactions_AspNetUsers_AppUserId",
            table: "BorrowTransactions",
            column: "AppUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_BorrowTransactions_AspNetUsers_UserId",
            table: "BorrowTransactions",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BorrowTransactions_AspNetUsers_AppUserId",
            table: "BorrowTransactions");

        migrationBuilder.DropForeignKey(
            name: "FK_BorrowTransactions_AspNetUsers_UserId",
            table: "BorrowTransactions");

        migrationBuilder.DropTable(
            name: "BorrowDetails");

        migrationBuilder.DropPrimaryKey(
            name: "PK_BorrowTransactions",
            table: "BorrowTransactions");

        migrationBuilder.RenameTable(
            name: "BorrowTransactions",
            newName: "LoanTransactions");

        migrationBuilder.RenameIndex(
            name: "IX_BorrowTransactions_UserId",
            table: "LoanTransactions",
            newName: "IX_LoanTransactions_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_BorrowTransactions_AppUserId",
            table: "LoanTransactions",
            newName: "IX_LoanTransactions_AppUserId");

        migrationBuilder.AddColumn<int>(
            name: "BookId",
            table: "LoanTransactions",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReturnedAt",
            table: "LoanTransactions",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddPrimaryKey(
            name: "PK_LoanTransactions",
            table: "LoanTransactions",
            column: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_LoanTransactions_BookId",
            table: "LoanTransactions",
            column: "BookId");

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
}
