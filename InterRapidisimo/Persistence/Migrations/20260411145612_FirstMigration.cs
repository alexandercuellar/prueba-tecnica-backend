using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "TEST");

            migrationBuilder.CreateTable(
                name: "AcademicPrograms",
                schema: "TEST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Credits = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    RegisteredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicPrograms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Professors",
                schema: "TEST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirstLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    RegisteredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Professors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                schema: "TEST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirstLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ProgramId = table.Column<int>(type: "int", nullable: false),
                    RegisteredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_AcademicPrograms_ProgramId",
                        column: x => x.ProgramId,
                        principalSchema: "TEST",
                        principalTable: "AcademicPrograms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                schema: "TEST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Credits = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ProfessorId = table.Column<int>(type: "int", nullable: false),
                    RegisteredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subjects_Professors_ProfessorId",
                        column: x => x.ProfessorId,
                        principalSchema: "TEST",
                        principalTable: "Professors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentSubjects",
                schema: "TEST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    RegisteredBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSubjects_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "TEST",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentSubjects_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalSchema: "TEST",
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "TEST",
                table: "AcademicPrograms",
                columns: new[] { "Id", "Created", "Credits", "LastModified", "LastModifiedBy", "Name", "RegisteredBy", "Status" },
                values: new object[] { 1, new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "Sistemas", "0214", 1 });

            migrationBuilder.InsertData(
                schema: "TEST",
                table: "Professors",
                columns: new[] { "Id", "ContractNumber", "Created", "FirstLastName", "FirstName", "LastModified", "LastModifiedBy", "RegisteredBy", "SecondLastName", "SecondName", "Status" },
                values: new object[,]
                {
                    { 1, "N001", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cuellar", "Alexander", null, null, "0214", null, null, 1 },
                    { 2, "N002", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Martinez", "Pedro", null, null, "0214", null, null, 1 },
                    { 3, "N003", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lopez", "Juan", null, null, "0214", null, null, 1 },
                    { 4, "N005", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Perez", "Camilo", null, null, "0214", null, null, 1 },
                    { 5, "N00177", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimenez", "Fernando", null, null, "0214", null, null, 1 }
                });

            migrationBuilder.InsertData(
                schema: "TEST",
                table: "Subjects",
                columns: new[] { "Id", "Code", "Created", "Credits", "Description", "LastModified", "LastModifiedBy", "Name", "ProfessorId", "RegisteredBy", "Status" },
                values: new object[,]
                {
                    { 1, "INGM0112", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Matemáticas discretas", 1, "0214", 1 },
                    { 2, "INGM0122", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Cálculo Integral", 1, "0214", 1 },
                    { 3, "INGM0132", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Álgebra lineal", 2, "0214", 1 },
                    { 4, "INGM0142", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Fisíca Matemática", 2, "0214", 1 },
                    { 5, "INGM0152", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Bases de datos", 3, "0214", 1 },
                    { 6, "INGM0162", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Estructura de Datos", 3, "0214", 1 },
                    { 7, "INGM01552", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Redes", 4, "0214", 1 },
                    { 8, "INGM01672", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Lógica I", 4, "0214", 1 },
                    { 9, "INGM0172", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Lógica II", 5, "0214", 1 },
                    { 10, "INGM0182", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, "Lógica III", 5, "0214", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Professors_ContractNumber",
                schema: "TEST",
                table: "Professors",
                column: "ContractNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                schema: "TEST",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProgramId",
                schema: "TEST",
                table: "Students",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjects_StudentId_SubjectId",
                schema: "TEST",
                table: "StudentSubjects",
                columns: new[] { "StudentId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjects_SubjectId",
                schema: "TEST",
                table: "StudentSubjects",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_Code",
                schema: "TEST",
                table: "Subjects",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_ProfessorId",
                schema: "TEST",
                table: "Subjects",
                column: "ProfessorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentSubjects",
                schema: "TEST");

            migrationBuilder.DropTable(
                name: "Students",
                schema: "TEST");

            migrationBuilder.DropTable(
                name: "Subjects",
                schema: "TEST");

            migrationBuilder.DropTable(
                name: "AcademicPrograms",
                schema: "TEST");

            migrationBuilder.DropTable(
                name: "Professors",
                schema: "TEST");
        }
    }
}
