using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIProcurementAssistant.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFulfillmentAndOrderedPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FulfilledAt",
                table: "PurchaseRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FulfilledBy",
                table: "PurchaseRequests",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OrderedUnitPrice",
                table: "PurchaseRequestItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FulfilledAt",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "FulfilledBy",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "OrderedUnitPrice",
                table: "PurchaseRequestItems");
        }
    }
}
