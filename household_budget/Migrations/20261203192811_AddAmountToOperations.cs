using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace household_budget.Migrations
{
    /// <inheritdoc />
    public partial class AddAmountToOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "amount",
                table: "operations",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "amount",
                table: "operations");
        }
    }
}
