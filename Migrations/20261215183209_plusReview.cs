using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace protien_bar_api.Migrations
{
    /// <inheritdoc />
    public partial class plusReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "Bars",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                table: "Bars");
        }
    }
}
