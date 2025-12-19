using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Forum.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<string>(
                name: "residential_zip_code",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "website",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "administrator",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    password = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    address_zip_code = table.Column<string>(type: "text", nullable: false),
                    address_street = table.Column<string>(type: "text", nullable: false),
                    address_number = table.Column<string>(type: "text", nullable: false),
                    address_complement = table.Column<string>(type: "text", nullable: false),
                    address_neighborhood = table.Column<string>(type: "text", nullable: false),
                    address_city = table.Column<string>(type: "text", nullable: false),
                    address_state = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_administrator", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_administrator_email",
                table: "administrator",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "administrator");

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

            migrationBuilder.DropColumn(
                name: "residential_zip_code",
                table: "user");

            migrationBuilder.DropColumn(
                name: "website",
                table: "user");
        }
    }
}
