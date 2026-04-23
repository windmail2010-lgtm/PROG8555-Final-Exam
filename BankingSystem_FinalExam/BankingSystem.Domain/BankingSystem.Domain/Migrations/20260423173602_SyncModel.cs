using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingSystem.Domain.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove any existing conflicting seed rows before inserting the corrected seed.
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "DateOfBirth", "Email", "FirstName", "LastName" },
                values: new object[] { 1, null, "bob.smith@email.com", "Bob", "Smith" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "DateOfBirth", "Email", "FirstName", "LastName" },
                values: new object[] { 2, null, "bob.smith@email.com", "Bob", "Smith" });
        }
    }
}
