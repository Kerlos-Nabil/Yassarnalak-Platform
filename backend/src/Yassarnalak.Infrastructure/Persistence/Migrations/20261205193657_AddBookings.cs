using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Yassarnalak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    parent_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    child_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    doctor_id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    slot = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Confirmed"),
                    notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    cancelled_at = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookings", x => x.id);
                    table.ForeignKey(
                        name: "FK_bookings_child_child_id",
                        column: x => x.child_id,
                        principalTable: "child",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_bookings_doctor_doctor_id",
                        column: x => x.doctor_id,
                        principalTable: "doctor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_bookings_parent_parent_id",
                        column: x => x.parent_id,
                        principalTable: "parent",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_child_id",
                table: "bookings",
                column: "child_id");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_doctor_date_slot_active",
                table: "bookings",
                columns: new[] { "doctor_id", "date", "slot" },
                unique: true,
                filter: "[status] <> N'Cancelled'");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_doctor_id_status_date",
                table: "bookings",
                columns: new[] { "doctor_id", "status", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_parent_child_doctor_confirmed",
                table: "bookings",
                columns: new[] { "parent_id", "child_id", "doctor_id" },
                unique: true,
                filter: "[status] = N'Confirmed'");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_parent_id_status_date",
                table: "bookings",
                columns: new[] { "parent_id", "status", "date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bookings");
        }
    }
}
