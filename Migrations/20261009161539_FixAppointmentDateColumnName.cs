using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Appointment_app_api.Migrations
{
    /// <inheritdoc />
    public partial class FixAppointmentDateColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AppointentDate",
                table: "Appointments",
                newName: "AppointmentDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AppointmentDate",
                table: "Appointments",
                newName: "AppointentDate");
        }
    }
}
