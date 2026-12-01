using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChildProfessionalLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChildProfessionalLinks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChildId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProfessionalId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EndedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChildProfessionalLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChildProfessionalLinks_Professional_ProfessionalId",
                        column: x => x.ProfessionalId,
                        principalTable: "Professional",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChildProfessionalLinks_child_ChildId",
                        column: x => x.ChildId,
                        principalTable: "child",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChildProfessionalLinks_ChildId_ProfessionalId_Status",
                table: "ChildProfessionalLinks",
                columns: new[] { "ChildId", "ProfessionalId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ChildProfessionalLinks_ProfessionalId",
                table: "ChildProfessionalLinks",
                column: "ProfessionalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChildProfessionalLinks");
        }
    }
}
