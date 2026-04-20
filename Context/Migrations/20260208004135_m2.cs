using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UCCD_App.Context.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Faculty",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GraduationYear",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NationalID",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Email", "Faculty", "FullName", "Gender", "GraduationYear", "NationalID", "Phone" },
                values: new object[,]
                {
                    { 1, "ahmed1@test.com", "Engineering", "Ahmed Ali Hassan", "Male", "2025", "29801011234567", "0100000001" },
                    { 2, "sara2@test.com", "Computer Science", "Sara Mohamed Ali", "Female", "2024", "29902021234567", "0100000002" },
                    { 3, "omar3@test.com", "Business", "Omar Khaled Mahmoud", "Male", "2026", "30003031234567", "0100000003" },
                    { 4, "nada4@test.com", "Arts", "Nada Adel Hussein", "Female", "2023", "30104041234567", "0100000004" },
                    { 5, "mohamed5@test.com", "Engineering", "Mohamed Samir Fathy", "Male", "2025", "30205051234567", "0100000005" },
                    { 6, "rana6@test.com", "Medicine", "Rana Tarek Amin", "Female", "2027", "30306061234567", "0100000006" },
                    { 7, "youssef7@test.com", "Computer Science", "Youssef Adel Nabil", "Male", "2024", "30407071234567", "0100000007" },
                    { 8, "laila8@test.com", "Pharmacy", "Laila Ibrahim Said", "Female", "2026", "30508081234567", "0100000008" },
                    { 9, "hassan9@test.com", "Law", "Hassan Mostafa Eid", "Male", "2025", "30609091234567", "0100000009" },
                    { 10, "dina10@test.com", "Commerce", "Dina Hany Refaat", "Female", "2023", "30710101234567", "0100000010" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "Faculty",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "GraduationYear",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "NationalID",
                table: "AspNetUsers");
        }
    }
}
