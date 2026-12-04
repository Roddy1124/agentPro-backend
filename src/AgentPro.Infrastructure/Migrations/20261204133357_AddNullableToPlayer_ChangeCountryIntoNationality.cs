using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgentPro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNullableToPlayer_ChangeCountryIntoNationality : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Player",
                newName: "Nationality");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Player",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nationality",
                table: "Player",
                newName: "Country");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Player",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
