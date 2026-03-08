using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyWeddingManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConfigGuest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Wedding");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "Wedding",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Wedding",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Guest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "maybe"),
                    IdWedding = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guest", x => x.Id);
                    table.CheckConstraint("CK_Guest_Status", "Status IN ('present', 'maybe', 'not_present')");
                    table.ForeignKey(
                        name: "FK_Guest_Wedding_IdWedding",
                        column: x => x.IdWedding,
                        principalTable: "Wedding",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Guest_IdWedding",
                table: "Guest",
                column: "IdWedding");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Guest");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Wedding");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "Wedding",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Wedding",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
