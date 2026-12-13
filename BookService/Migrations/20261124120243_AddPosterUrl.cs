using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookService.Migrations;

/// <inheritdoc />
public partial class _20261124120243_AddPosterUrl : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PosterUrl",
            table: "Books",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PosterUrl",
            table: "Books");
    }
}
