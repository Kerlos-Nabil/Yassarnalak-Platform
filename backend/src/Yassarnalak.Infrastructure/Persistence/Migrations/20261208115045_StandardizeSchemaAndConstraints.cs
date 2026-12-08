using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StandardizeSchemaAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "doctor",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "WorkDaysJson",
                table: "doctor",
                newName: "work_days_json");

            migrationBuilder.RenameColumn(
                name: "SlotsJson",
                table: "doctor",
                newName: "slots_json");

            migrationBuilder.AlterColumn<string>(
                name: "TargetType",
                table: "AuditLogEntries",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TargetId",
                table: "AuditLogEntries",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Details",
                table: "AuditLogEntries",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AdminId",
                table: "AuditLogEntries",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Action",
                table: "AuditLogEntries",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "ix_specialist_reviewed_by",
                table: "specialist",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "ix_specialist_verification_status",
                table: "specialist",
                column: "verification_status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_specialist_avg_rating_range",
                table: "specialist",
                sql: "[avg_rating] IS NULL OR ([avg_rating] >= 0 AND [avg_rating] <= 5)");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise",
                column: "audio_file_id",
                unique: true,
                filter: "[audio_file_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_doctor_reviewed_by",
                table: "doctor",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "ix_doctor_verification_status",
                table: "doctor",
                column: "verification_status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_doctor_avg_rating_range",
                table: "doctor",
                sql: "[avg_rating] IS NULL OR ([avg_rating] >= 0 AND [avg_rating] <= 5)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_doctor_price_non_negative",
                table: "doctor",
                sql: "[price] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogEntries_AdminId",
                table: "AuditLogEntries",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogEntries_CreatedAt",
                table: "AuditLogEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogEntries_TargetType_TargetId",
                table: "AuditLogEntries",
                columns: new[] { "TargetType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_IsActive_Status_CreatedAt",
                table: "AspNetUsers",
                columns: new[] { "IsActive", "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_specialist_reviewed_by",
                table: "specialist");

            migrationBuilder.DropIndex(
                name: "ix_specialist_verification_status",
                table: "specialist");

            migrationBuilder.DropCheckConstraint(
                name: "CK_specialist_avg_rating_range",
                table: "specialist");

            migrationBuilder.DropIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise");

            migrationBuilder.DropIndex(
                name: "ix_doctor_reviewed_by",
                table: "doctor");

            migrationBuilder.DropIndex(
                name: "ix_doctor_verification_status",
                table: "doctor");

            migrationBuilder.DropCheckConstraint(
                name: "CK_doctor_avg_rating_range",
                table: "doctor");

            migrationBuilder.DropCheckConstraint(
                name: "CK_doctor_price_non_negative",
                table: "doctor");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogEntries_AdminId",
                table: "AuditLogEntries");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogEntries_CreatedAt",
                table: "AuditLogEntries");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogEntries_TargetType_TargetId",
                table: "AuditLogEntries");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_IsActive_Status_CreatedAt",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "doctor",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "work_days_json",
                table: "doctor",
                newName: "WorkDaysJson");

            migrationBuilder.RenameColumn(
                name: "slots_json",
                table: "doctor",
                newName: "SlotsJson");

            migrationBuilder.AlterColumn<string>(
                name: "TargetType",
                table: "AuditLogEntries",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TargetId",
                table: "AuditLogEntries",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Details",
                table: "AuditLogEntries",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AdminId",
                table: "AuditLogEntries",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "Action",
                table: "AuditLogEntries",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "ix_exercise_audio_file_id",
                table: "exercise",
                column: "audio_file_id");
        }
    }
}
