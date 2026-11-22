using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_CodeFirst.Migrations
{
    /// <inheritdoc />
    public partial class addSubjectFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Units_SubjectId",
                table: "Units",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Subjects_SubjectId",
                table: "Units",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_Subjects_SubjectId",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Units_SubjectId",
                table: "Units");
        }
    }
}
