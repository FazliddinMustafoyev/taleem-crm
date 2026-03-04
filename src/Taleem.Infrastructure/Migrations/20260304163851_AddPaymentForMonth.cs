using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taleem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentForMonth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ForMonth",
                table: "Payments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ForMonth",
                table: "Payments");
        }
    }
}
