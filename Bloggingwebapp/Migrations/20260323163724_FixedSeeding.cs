using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bloggingwebapp.Migrations
{
    /// <inheritdoc />
    public partial class FixedSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Posts related to technology.", "Technology" },
                    { 2, "Posts related to lifestyle.", "Lifestyle" },
                    { 3, "Posts related to Health.", "Health" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Author", "CategoryId", "Content", "Created", "Featureimagepath", "Title" },
                values: new object[,]
                {
                    { 1, "john doe", 1, "ASP.NET Core is a cross-platform, high-performance framework for building modern, cloud-based, Internet-connected applications.", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy.jpg", "Introduction to ASP.NET Core" },
                    { 2, "john doe", 2, "Maintaining a healthy lifestyle is essential for overall well-being. Here are 10 tips to help you achieve that.", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy.jpg", "10 Tips for a Healthy Lifestyle" },
                    { 3, "john doe", 3, "Regular exercise has numerous benefits for both physical and mental health. Here are some of the key advantages.", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy.jpg", "The Benefits of Regular Exercise" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
