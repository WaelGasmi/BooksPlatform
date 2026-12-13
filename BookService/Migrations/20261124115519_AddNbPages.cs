using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookService.Migrations;

/// <inheritdoc />
public partial class _20261124115519_AddNbPages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "NbPages",
            table: "Books",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "NbPages",
            table: "Books");
    }
}
