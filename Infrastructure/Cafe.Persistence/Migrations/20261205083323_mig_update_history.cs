using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cafe.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_update_history : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MainDescriprtion",
                table: "Histories",
                newName: "MainDescription");

            migrationBuilder.AlterColumn<string>(
                name: "Description2",
                table: "Histories",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MainDescription",
                table: "Histories",
                newName: "MainDescriprtion");

            migrationBuilder.AlterColumn<string>(
                name: "Description2",
                table: "Histories",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
