using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_booking_options_bookings_booking_id",
                table: "booking_options");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_options_options_option_id",
                table: "booking_options");

            migrationBuilder.AddForeignKey(
                name: "fk_booking_options_bookings_id",
                table: "booking_options",
                column: "booking_id",
                principalTable: "bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_options_options_id",
                table: "booking_options",
                column: "option_id",
                principalTable: "options",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_booking_options_bookings_id",
                table: "booking_options");

            migrationBuilder.DropForeignKey(
                name: "fk_booking_options_options_id",
                table: "booking_options");

            migrationBuilder.AddForeignKey(
                name: "fk_booking_options_bookings_booking_id",
                table: "booking_options",
                column: "booking_id",
                principalTable: "bookings",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_booking_options_options_option_id",
                table: "booking_options",
                column: "option_id",
                principalTable: "options",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
