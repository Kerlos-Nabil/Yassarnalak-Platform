using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExercises : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "exercise",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    specialist_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    template_id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    learning_difficulty = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    skill_area = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    level = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    audio_text = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    private_note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    questions = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exercise", x => x.id);
                    table.ForeignKey(
                        name: "FK_exercise_exercise_template_template_id",
                        column: x => x.template_id,
                        principalTable: "exercise_template",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_exercise_specialist_specialist_id",
                        column: x => x.specialist_id,
                        principalTable: "specialist",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_exercise_specialist_status",
                table: "exercise",
                columns: new[] { "specialist_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_exercise_template_id",
                table: "exercise",
                column: "template_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "exercise");
        }
    }
}
