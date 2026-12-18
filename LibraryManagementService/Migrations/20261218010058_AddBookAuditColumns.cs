using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementService.Migrations;

/// <inheritdoc />
public partial class _20261218010058_AddBookAuditColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Books",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Books",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Books");
    }
}
