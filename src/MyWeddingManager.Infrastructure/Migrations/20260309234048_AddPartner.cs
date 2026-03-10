using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyWeddingManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPartner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Guest_Status1",
                table: "Guest");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Guest_Status",
                table: "Expense");

            migrationBuilder.AddColumn<decimal>(
                name: "Budget",
                table: "Wedding",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "IdPartner",
                table: "Expense",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Partner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdWedding = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partner", x => x.Id);
                    table.CheckConstraint("CK_Partner_Role", "Role IN ('bride', 'groom')");
                    table.ForeignKey(
                        name: "FK_Partner_Wedding_IdWedding",
                        column: x => x.IdWedding,
                        principalTable: "Wedding",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Guest_Status",
                table: "Guest",
                sql: "Status IN ('present', 'maybe', 'not_present')");

            migrationBuilder.CreateIndex(
                name: "IX_Expense_IdPartner",
                table: "Expense",
                column: "IdPartner");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Partner_Status",
                table: "Expense",
                sql: "Status IN ('paid', 'unpaid')");

            migrationBuilder.CreateIndex(
                name: "IX_Partner_IdWedding",
                table: "Partner",
                column: "IdWedding");

            migrationBuilder.AddForeignKey(
                name: "FK_Expense_Partner_IdPartner",
                table: "Expense",
                column: "IdPartner",
                principalTable: "Partner",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expense_Partner_IdPartner",
                table: "Expense");

            migrationBuilder.DropTable(
                name: "Partner");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Guest_Status",
                table: "Guest");

            migrationBuilder.DropIndex(
                name: "IX_Expense_IdPartner",
                table: "Expense");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Partner_Status",
                table: "Expense");

            migrationBuilder.DropColumn(
                name: "Budget",
                table: "Wedding");

            migrationBuilder.DropColumn(
                name: "IdPartner",
                table: "Expense");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Guest_Status1",
                table: "Guest",
                sql: "Status IN ('present', 'maybe', 'not_present')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Guest_Status",
                table: "Expense",
                sql: "Status IN ('paid', 'unpaid')");
        }
    }
}
