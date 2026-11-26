using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OPD_Management_Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Photo",
                table: "Doctor_Profile",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoContentType",
                table: "Doctor_Profile",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Photo",
                table: "Doctor_Profile");

            migrationBuilder.DropColumn(
                name: "PhotoContentType",
                table: "Doctor_Profile");
        }
    }
}
