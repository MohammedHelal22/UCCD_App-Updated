using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UCCD_App.Context.Migrations
{
    /// <inheritdoc />
    public partial class m3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Capacity", "CertificationFee", "Duration", "Name", "Price", "StartDate", "Type" },
                values: new object[,]
                {
                    { 1, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 2, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 3, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 4, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 5, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 6, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 7, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 8, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 9, 0, 0m, 0, "", 0m, null, "WorksShop" },
                    { 10, 0, 0m, 0, "", 0m, null, "WorksShop" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
