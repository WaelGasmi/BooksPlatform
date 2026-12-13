using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookService.Migrations;

/// <inheritdoc />
public partial class _20261124162659_AddPublicationLanguagePublisher : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Language",
            table: "Books",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PublicationYear",
            table: "Books",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Publisher",
            table: "Books",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Language",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "PublicationYear",
            table: "Books");

        migrationBuilder.DropColumn(
            name: "Publisher",
            table: "Books");
    }
}
