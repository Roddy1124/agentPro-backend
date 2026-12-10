using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgentPro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addBirthDateToPlayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "Player",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "Player");
        }
    }
}
