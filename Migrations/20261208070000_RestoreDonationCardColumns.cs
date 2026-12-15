using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NGO.Data;

#nullable disable

namespace NGO.Migrations
{
    /// <summary>
    /// Restores the card detail columns used by the donation flow. They are added
    /// conditionally so this migration is safe on databases that still have them.
    /// </summary>
    [DbContext(typeof(NGOContext))]
    [Migration("20261208070000_RestoreDonationCardColumns")]
    public partial class RestoreDonationCardColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Donations', 'CardBrand') IS NULL
    ALTER TABLE [dbo].[Donations] ADD [CardBrand] nvarchar(30) NULL;
IF COL_LENGTH('dbo.Donations', 'CardLast4') IS NULL
    ALTER TABLE [dbo].[Donations] ADD [CardLast4] nvarchar(4) NULL;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Donations', 'CardBrand') IS NOT NULL
    ALTER TABLE [dbo].[Donations] DROP COLUMN [CardBrand];
IF COL_LENGTH('dbo.Donations', 'CardLast4') IS NOT NULL
    ALTER TABLE [dbo].[Donations] DROP COLUMN [CardLast4];
");
        }
    }
}
