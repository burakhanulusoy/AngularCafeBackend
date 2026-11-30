using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafe.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class added_contact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedMonth",
                table: "Histories",
                newName: "MainDescriprtion");

            migrationBuilder.RenameColumn(
                name: "CreatedDay",
                table: "Histories",
                newName: "ImageUrl");

            migrationBuilder.AddColumn<string>(
                name: "Description2",
                table: "Histories",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description2",
                table: "Histories");

            migrationBuilder.RenameColumn(
                name: "MainDescriprtion",
                table: "Histories",
                newName: "CreatedMonth");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Histories",
                newName: "CreatedDay");
        }
    }
}
