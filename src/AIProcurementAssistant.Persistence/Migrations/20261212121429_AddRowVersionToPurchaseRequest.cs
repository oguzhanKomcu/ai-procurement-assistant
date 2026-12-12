using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIProcurementAssistant.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRowVersionToPurchaseRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "PurchaseRequests",
                type: "rowversion",
                rowVersion: true,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "PurchaseRequests");
        }
    }
}
