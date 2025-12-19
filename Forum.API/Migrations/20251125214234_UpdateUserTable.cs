using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forum.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "commercial_city",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_complement",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_neighborhood",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_number",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_state",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_street",
                table: "user");

            migrationBuilder.DropColumn(
                name: "commercial_zip_code",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_city",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_complement",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_neighborhood",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_number",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_state",
                table: "user");

            migrationBuilder.DropColumn(
                name: "residential_street",
                table: "user");

            migrationBuilder.RenameColumn(
                name: "residential_zip_code",
                table: "user",
                newName: "bio");

            migrationBuilder.AddColumn<int>(
                name: "type",
                table: "user",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "type",
                table: "user");

            migrationBuilder.RenameColumn(
                name: "bio",
                table: "user",
                newName: "residential_zip_code");

            migrationBuilder.AddColumn<string>(
                name: "commercial_city",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_complement",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_neighborhood",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_number",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_state",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_street",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "commercial_zip_code",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_city",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_complement",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_neighborhood",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_number",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_state",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "residential_street",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
