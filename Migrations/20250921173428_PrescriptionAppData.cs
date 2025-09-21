using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PrescriptionApp.Migrations
{
    /// <inheritdoc />
    public partial class PrescriptionAppData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prescription",
                columns: table => new
                {
                    PrescriptionId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedicationName = table.Column<string>(type: "TEXT", nullable: false),
                    FillStatus = table.Column<string>(type: "TEXT", nullable: false),
                    Cost = table.Column<string>(type: "TEXT", nullable: false),
                    RequestTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescription", x => x.PrescriptionId);
                });

            migrationBuilder.InsertData(
                table: "Prescription",
                columns: new[] { "PrescriptionId", "Cost", "FillStatus", "MedicationName", "RequestTime" },
                values: new object[,]
                {
                    { 1, "19.99", "New", "Atorvastatin", new DateTime(2025, 9, 20, 10, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "12.49", "Filled", "Lisinopril", new DateTime(2025, 9, 18, 14, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "9.75", "Pending", "Metformin", new DateTime(2025, 9, 15, 9, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "15.00", "New", "Amlodipine", new DateTime(2025, 9, 21, 11, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prescription");
        }
    }
}
