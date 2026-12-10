using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgentPro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NewPropsToClub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Club",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Club",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StadiumName",
                table: "Club",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Club");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Club");

            migrationBuilder.DropColumn(
                name: "StadiumName",
                table: "Club");
        }
    }
}
