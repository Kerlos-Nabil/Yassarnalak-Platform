using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommunityQuestionsAnswersLikes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    parent_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pending"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    published_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_questions", x => x.id);
                    table.ForeignKey(
                        name: "FK_questions_parent_parent_id",
                        column: x => x.parent_id,
                        principalTable: "parent",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "answers",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    question_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    specialist_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    body = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_answers", x => x.id);
                    table.ForeignKey(
                        name: "FK_answers_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_answers_specialist_specialist_id",
                        column: x => x.specialist_id,
                        principalTable: "specialist",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "question_likes",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    question_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    parent_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_question_likes", x => x.id);
                    table.ForeignKey(
                        name: "FK_question_likes_parent_parent_id",
                        column: x => x.parent_id,
                        principalTable: "parent",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_question_likes_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_answers_question_id",
                table: "answers",
                column: "question_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_answers_specialist_id_created_at",
                table: "answers",
                columns: new[] { "specialist_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_question_likes_parent_id",
                table: "question_likes",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_question_likes_question_id_parent_id",
                table: "question_likes",
                columns: new[] { "question_id", "parent_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_questions_parent_id_created_at",
                table: "questions",
                columns: new[] { "parent_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_questions_status_category_published_at",
                table: "questions",
                columns: new[] { "status", "category", "published_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "answers");

            migrationBuilder.DropTable(
                name: "question_likes");

            migrationBuilder.DropTable(
                name: "questions");
        }
    }
}
