using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HEPTEKSTIL.Migrations
{
    /// <inheritdoc />
    public partial class RestoreCategoryCoverImagePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/categories/kazak.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://cdn.dsmcdn.com/mnresize/340/520/ty1795/prod/QC_PREP/20251205/09/1ec99a2c-6c96-37c1-9252-95b5d788a25f/1_org_zoom.jpg");
        }
    }
}
