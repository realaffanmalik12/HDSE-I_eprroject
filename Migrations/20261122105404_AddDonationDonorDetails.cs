using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NGO.Migrations
{
    /// <inheritdoc />
    public partial class AddDonationDonorDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DonorEmail",
                table: "Donations",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DonorName",
                table: "Donations",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE donations SET DonorName = COALESCE(NULLIF(users.FullName, ''), users.UserName), DonorEmail = COALESCE(users.Email, '') FROM Donations AS donations INNER JOIN AspNetUsers AS users ON users.Id = donations.UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonorEmail",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "DonorName",
                table: "Donations");
        }
    }
}
