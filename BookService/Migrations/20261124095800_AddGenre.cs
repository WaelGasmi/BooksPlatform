using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookService.Migrations;

/// <inheritdoc />
public partial class _20261124095800_AddGenre : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Genre",
            table: "Books",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Genre",
            table: "Books");
    }
}
