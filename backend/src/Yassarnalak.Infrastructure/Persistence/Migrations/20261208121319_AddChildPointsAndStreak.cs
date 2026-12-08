using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChildPointsAndStreak : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "current_streak",
                table: "child",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "last_activity_date",
                table: "child",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "longest_streak",
                table: "child",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "points",
                table: "child",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_child_leaderboard",
                table: "child",
                columns: new[] { "points", "current_streak", "longest_streak" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Child_CurrentStreak_NonNegative",
                table: "child",
                sql: "[current_streak] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Child_LongestStreak_NonNegative",
                table: "child",
                sql: "[longest_streak] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Child_Points_NonNegative",
                table: "child",
                sql: "[points] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_child_leaderboard",
                table: "child");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Child_CurrentStreak_NonNegative",
                table: "child");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Child_LongestStreak_NonNegative",
                table: "child");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Child_Points_NonNegative",
                table: "child");

            migrationBuilder.DropColumn(
                name: "current_streak",
                table: "child");

            migrationBuilder.DropColumn(
                name: "last_activity_date",
                table: "child");

            migrationBuilder.DropColumn(
                name: "longest_streak",
                table: "child");

            migrationBuilder.DropColumn(
                name: "points",
                table: "child");
        }
    }
}
