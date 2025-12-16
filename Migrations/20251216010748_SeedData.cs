using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerID", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "john.smith@example.com", "John Smith", "+1-555-0101" },
                    { 2, "emma.j@example.com", "Emma Johnson", "+1-555-0102" },
                    { 3, "m.brown@example.com", "Michael Brown", "+1-555-0103" },
                    { 4, "sarah.davis@example.com", "Sarah Davis", "+1-555-0104" },
                    { 5, "r.wilson@example.com", "Robert Wilson", "+1-555-0105" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Amount", "Color", "Description", "ImagePath", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 15, "Silver", "High-performance business laptop with 16GB RAM", null, "Laptop HP ProBook", "electronics" },
                    { 2, 50, "Black", "Ergonomic wireless mouse with USB receiver", null, "Wireless Mouse", "electronics" },
                    { 3, 8, "Brown", "Wooden desk with storage drawers", null, "Office Desk", "office suppliers" },
                    { 4, 200, "White", "500 sheets per pack, premium quality", null, "Printer Paper A4", "office suppliers" },
                    { 5, 25, "Black", "High-quality ceramic brake pads", null, "Brake Pads", "car parts" },
                    { 6, 12, "Black", "Full HD IPS display with HDMI port", null, "LED Monitor 24\"", "electronics" },
                    { 7, 40, "Blue", "Premium oil filter for various car models", null, "Oil Filter", "car parts" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderID", "Order_type", "customerID" },
                values: new object[,]
                {
                    { 1, "Purchase", 1 },
                    { 2, "Service", 1 },
                    { 3, "Purchase", 2 },
                    { 4, "Rental", 3 },
                    { 5, "Purchase", 3 },
                    { 6, "Service", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerID",
                keyValue: 4);
        }
    }
}
