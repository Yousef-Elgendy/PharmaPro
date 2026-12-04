using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaPro.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSaleItemBatchesAndVoidMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleItems_StockBatches_BatchId",
                table: "SaleItems");

            migrationBuilder.DropIndex(
                name: "IX_SaleItems_BatchId",
                table: "SaleItems");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "SaleItems");

            migrationBuilder.AddColumn<string>(
                name: "VoidReason",
                table: "Sales",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VoidedAt",
                table: "Sales",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VoidedByUserId",
                table: "Sales",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SaleItemBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuantityTaken = table.Column<int>(type: "INTEGER", nullable: false),
                    SaleItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    BatchId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItemBatches", x => x.Id);
                    table.CheckConstraint("CK_SaleItemBatch_QuantityTaken", "[QuantityTaken] > 0");
                    table.ForeignKey(
                        name: "FK_SaleItemBatches_SaleItems_SaleItemId",
                        column: x => x.SaleItemId,
                        principalTable: "SaleItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleItemBatches_StockBatches_BatchId",
                        column: x => x.BatchId,
                        principalTable: "StockBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_VoidedByUserId",
                table: "Sales",
                column: "VoidedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemBatches_BatchId",
                table: "SaleItemBatches",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemBatches_SaleItemId",
                table: "SaleItemBatches",
                column: "SaleItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Users_VoidedByUserId",
                table: "Sales",
                column: "VoidedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Users_VoidedByUserId",
                table: "Sales");

            migrationBuilder.DropTable(
                name: "SaleItemBatches");

            migrationBuilder.DropIndex(
                name: "IX_Sales_VoidedByUserId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "VoidReason",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "VoidedAt",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "VoidedByUserId",
                table: "Sales");

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "SaleItems",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_BatchId",
                table: "SaleItems",
                column: "BatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleItems_StockBatches_BatchId",
                table: "SaleItems",
                column: "BatchId",
                principalTable: "StockBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
