using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaPro.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AllowSignedStockMovementDelta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_StockMovement_QuantityChange",
                table: "StockMovements");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StockMovement_QuantityChange",
                table: "StockMovements",
                sql: "[QuantityChange] <> 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_StockMovement_QuantityChange",
                table: "StockMovements");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StockMovement_QuantityChange",
                table: "StockMovements",
                sql: "[QuantityChange] > 0");
        }
    }
}
