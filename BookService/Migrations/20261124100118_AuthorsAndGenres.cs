using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookService.Migrations;

/// <inheritdoc />
public partial class _20261124100118_AuthorsAndGenres : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Author",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "Genre",
            table: "Books");

        migrationBuilder.AlterColumn<string>(
            name: "ISBN",
            table: "Books",
            type: "TEXT",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Authors",
            table: "Books",
            type: "TEXT",
            nullable: false,
            defaultValue: "[]");

        migrationBuilder.AddColumn<string>(
            name: "Genres",
            table: "Books",
            type: "TEXT",
            nullable: false,
            defaultValue: "[]");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Authors",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "Genres",
            table: "Books");

        migrationBuilder.AlterColumn<string>(
            name: "ISBN",
            table: "Books",
            type: "TEXT",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "TEXT");

        migrationBuilder.AddColumn<string>(
            name: "Author",
            table: "Books",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Genre",
            table: "Books",
            type: "TEXT",
            nullable: true);
    }
}
