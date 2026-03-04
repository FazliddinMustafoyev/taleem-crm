using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taleem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixPaymentStudentRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Payments_PaymentId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_PaymentId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "Students");

            migrationBuilder.Sql("DELETE FROM Payments");

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_StudentId",
                table: "Payments",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Students_StudentId",
                table: "Payments",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Students_StudentId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_StudentId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Payments");

            migrationBuilder.AddColumn<int>(
                name: "PaymentId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_PaymentId",
                table: "Students",
                column: "PaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Payments_PaymentId",
                table: "Students",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");
        }
    }
}
