using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementService.Migrations;

/// <inheritdoc />
public partial class _20261216221141_RenameBorrowTransactions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "BorrowingPeriodDays",
            table: "AspNetUsers",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BorrowingPeriodDays",
            table: "AspNetUsers");
    }
}
