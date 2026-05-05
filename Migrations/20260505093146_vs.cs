using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Admin_Task.Migrations
{
    /// <inheritdoc />
    public partial class vs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Category", "ImageUrl", "IsDeleted", "Title" },
                values: new object[,]
                {
                    { 1, "Marketing", "/images/projects/project1.jpg", false, "Website Builder" },
                    { 2, "SEO", "/images/projects/project2.jpg", false, "SEO Optimization" },
                    { 3, "Marketing", "/images/projects/project3.jpg", false, "Social Media" },
                    { 4, "Development", "/images/projects/project4.jpg", false, "E-Commerce" },
                    { 5, "Development", "/images/projects/project5.jpg", false, "Mobile App" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
