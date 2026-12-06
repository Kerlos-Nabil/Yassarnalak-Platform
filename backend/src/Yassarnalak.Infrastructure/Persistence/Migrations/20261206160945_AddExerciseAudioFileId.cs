using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExerciseAudioFileId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "audio_file_id",
                table: "exercise",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise",
                column: "audio_file_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise");

            migrationBuilder.DropColumn(
                name: "audio_file_id",
                table: "exercise");
        }
    }
}
