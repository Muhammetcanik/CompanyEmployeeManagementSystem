using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ManagementSystemApp.Repo2.Migrations
{
    public partial class initialCatalog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinSalary = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MaxSalary = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employees_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "CreateDate", "DeleteDate", "Description", "Name", "Status", "UpdateDate" },
                values: new object[,]
                {
                    { 1, "SW", new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4794), null, null, "Yazılım", 1, null },
                    { 2, "HR", new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4796), null, null, "İnsan Kaynakları", 1, null },
                    { 3, "AC", new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4813), null, null, "Muhasebe", 1, null }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "CreateDate", "DeleteDate", "MaxSalary", "MinSalary", "Status", "Title", "UpdateDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(5055), null, 5000m, 2200m, 1, "Junior Developer", null },
                    { 2, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(5059), null, 12000m, 6000m, 1, "Senior Developer", null },
                    { 3, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(5061), null, 10000m, 5000m, 1, "HR Manager", null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreateDate", "DeleteDate", "DepartmentId", "Email", "FirstName", "HireDate", "LastName", "Phone", "PositionId", "Salary", "Status", "Tc", "UpdateDate" },
                values: new object[] { 1, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4446), null, 1, "ahmet.yilmaz@example.com", "Ahmet", new DateTime(2025, 8, 23, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4465), "Yılmaz", "05551112233", 1, 25000m, 1, "11111111111", null });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreateDate", "DeleteDate", "DepartmentId", "Email", "FirstName", "HireDate", "LastName", "Phone", "PositionId", "Salary", "Status", "Tc", "UpdateDate" },
                values: new object[] { 2, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4469), null, 2, "ayse.kara@example.com", "Ayşe", new DateTime(2025, 8, 28, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4471), "Kara", "05554443322", 3, 30000m, 1, "22222222222", null });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreateDate", "DeleteDate", "DepartmentId", "Email", "FirstName", "HireDate", "LastName", "Phone", "PositionId", "Salary", "Status", "Tc", "UpdateDate" },
                values: new object[] { 3, new DateTime(2025, 8, 13, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4472), null, 1, "mehmet.demir@example.com", "Mehmet", new DateTime(2025, 8, 18, 23, 31, 4, 254, DateTimeKind.Local).AddTicks(4474), "Demir", "05556667788", 2, 36000m, 1, "33333333333", null });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_PositionId",
                table: "Employees",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Tc",
                table: "Employees",
                column: "Tc",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Positions");
        }
    }
}
