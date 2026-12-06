using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "assignment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    exercise_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    child_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    assigned_by = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    assigned_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    completed_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_assignment", x => x.id);
                    table.ForeignKey(
                        name: "FK_assignment_child_child_id",
                        column: x => x.child_id,
                        principalTable: "child",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_assignment_exercise_exercise_id",
                        column: x => x.exercise_id,
                        principalTable: "exercise",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_assignment_specialist_assigned_by",
                        column: x => x.assigned_by,
                        principalTable: "specialist",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_assignment_assigned_by",
                table: "assignment",
                column: "assigned_by");

            migrationBuilder.CreateIndex(
                name: "ix_assignment_child_status",
                table: "assignment",
                columns: new[] { "child_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_assignment_exercise",
                table: "assignment",
                column: "exercise_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "assignment");
        }
    }
}
