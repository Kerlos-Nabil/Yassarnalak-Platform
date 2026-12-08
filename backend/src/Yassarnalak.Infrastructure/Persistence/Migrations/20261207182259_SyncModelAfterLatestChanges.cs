using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterLatestChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bookings_exercise_ExerciseId",
                table: "bookings");

            migrationBuilder.DropColumn(
                name: "ExerciseId",
                table: "bookings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ExerciseId",
                table: "bookings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_bookings_exercise_ExerciseId",
                table: "bookings",
                column: "ExerciseId",
                principalTable: "exercise",
                principalColumn: "id");
        }
    }
}
