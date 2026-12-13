using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIProcurementAssistant.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestTypeAndOrderTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OrderedAt",
                table: "PurchaseRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderedBy",
                table: "PurchaseRequests",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedAt",
                table: "PurchaseRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceivedBy",
                table: "PurchaseRequests",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "PurchaseRequests",
                type: "int",
                nullable: false,
                // Existing rows become Department (1). EF suggested 0, which is not a valid RequestType.
                // Mevcut kayıtlar Department (1) olur. EF 0 önermişti, bu geçerli bir RequestType değil.
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_Type",
                table: "PurchaseRequests",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PurchaseRequests_Type",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "OrderedAt",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "OrderedBy",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ReceivedAt",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "ReceivedBy",
                table: "PurchaseRequests");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "PurchaseRequests");
        }
    }
}
