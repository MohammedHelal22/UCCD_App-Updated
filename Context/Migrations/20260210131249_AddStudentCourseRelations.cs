using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UCCD_App.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentCourseRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Courses_CouresId",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Students_StudentId",
                table: "StudentCourse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourse",
                table: "StudentCourse");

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

            migrationBuilder.RenameTable(
                name: "StudentCourse",
                newName: "StudentCourses");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourse_CouresId",
                table: "StudentCourses",
                newName: "IX_StudentCourses_CouresId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourses",
                table: "StudentCourses",
                columns: new[] { "StudentId", "CouresId" });

            migrationBuilder.CreateTable(
                name: "Wishlists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wishlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wishlists_AspNetUsers_StudentId",
                        column: x => x.StudentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Wishlists_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_CourseId",
                table: "Wishlists",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_StudentId",
                table: "Wishlists",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourses_Courses_CouresId",
                table: "StudentCourses",
                column: "CouresId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourses_Students_StudentId",
                table: "StudentCourses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourses_Courses_CouresId",
                table: "StudentCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourses_Students_StudentId",
                table: "StudentCourses");

            migrationBuilder.DropTable(
                name: "Wishlists");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourses",
                table: "StudentCourses");

            migrationBuilder.RenameTable(
                name: "StudentCourses",
                newName: "StudentCourse");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourses_CouresId",
                table: "StudentCourse",
                newName: "IX_StudentCourse_CouresId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourse",
                table: "StudentCourse",
                columns: new[] { "StudentId", "CouresId" });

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

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Courses_CouresId",
                table: "StudentCourse",
                column: "CouresId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Students_StudentId",
                table: "StudentCourse",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
