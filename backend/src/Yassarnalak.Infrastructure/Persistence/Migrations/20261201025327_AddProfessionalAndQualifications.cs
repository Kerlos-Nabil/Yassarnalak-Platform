using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProfessionalAndQualifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctor_AspNetUsers_Id",
                table: "doctor");

            migrationBuilder.DropForeignKey(
                name: "FK_specialist_AspNetUsers_Id",
                table: "specialist");

            migrationBuilder.DropColumn(
                name: "avg_rating",
                table: "specialist");

            migrationBuilder.DropColumn(
                name: "bio",
                table: "specialist");

            migrationBuilder.DropColumn(
                name: "experience_years",
                table: "specialist");

            migrationBuilder.DropColumn(
                name: "verification_status",
                table: "specialist");

            migrationBuilder.DropColumn(
                name: "avg_rating",
                table: "doctor");

            migrationBuilder.DropColumn(
                name: "bio",
                table: "doctor");

            migrationBuilder.DropColumn(
                name: "experience_years",
                table: "doctor");

            migrationBuilder.DropColumn(
                name: "specialty",
                table: "doctor");

            migrationBuilder.DropColumn(
                name: "verification_status",
                table: "doctor");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "doctor",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Professional",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    specialty = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    experience_years = table.Column<short>(type: "smallint", nullable: true),
                    bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    verification_status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    avg_rating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    LicenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Workplace = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Professional", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Professional_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Qualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionalId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Qualifications_Professional_ProfessionalId",
                        column: x => x.ProfessionalId,
                        principalTable: "Professional",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Qualifications_ProfessionalId",
                table: "Qualifications",
                column: "ProfessionalId");

            migrationBuilder.AddForeignKey(
                name: "FK_doctor_Professional_Id",
                table: "doctor",
                column: "Id",
                principalTable: "Professional",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_specialist_Professional_Id",
                table: "specialist",
                column: "Id",
                principalTable: "Professional",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctor_Professional_Id",
                table: "doctor");

            migrationBuilder.DropForeignKey(
                name: "FK_specialist_Professional_Id",
                table: "specialist");

            migrationBuilder.DropTable(
                name: "Qualifications");

            migrationBuilder.DropTable(
                name: "Professional");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "doctor");

            migrationBuilder.AddColumn<decimal>(
                name: "avg_rating",
                table: "specialist",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bio",
                table: "specialist",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "experience_years",
                table: "specialist",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "verification_status",
                table: "specialist",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "pending");

            migrationBuilder.AddColumn<decimal>(
                name: "avg_rating",
                table: "doctor",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bio",
                table: "doctor",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "experience_years",
                table: "doctor",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "specialty",
                table: "doctor",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "verification_status",
                table: "doctor",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "pending");

            migrationBuilder.AddForeignKey(
                name: "FK_doctor_AspNetUsers_Id",
                table: "doctor",
                column: "Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_specialist_AspNetUsers_Id",
                table: "specialist",
                column: "Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
