using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIProcurementAssistant.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductNameToPurchaseRequestItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductName",
                table: "PurchaseRequestItems",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductName",
                table: "PurchaseRequestItems");
        }
    }
}
