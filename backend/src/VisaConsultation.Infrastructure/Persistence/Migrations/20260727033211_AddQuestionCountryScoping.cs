using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisaConsultation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionCountryScoping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsGeneral",
                table: "ConsultationQuestions",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "QuestionCountries",
                columns: table => new
                {
                    ConsultationQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CountriesId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionCountries", x => new { x.ConsultationQuestionId, x.CountriesId });
                    table.ForeignKey(
                        name: "FK_QuestionCountries_ConsultationQuestions_ConsultationQuestio~",
                        column: x => x.ConsultationQuestionId,
                        principalTable: "ConsultationQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionCountries_Countries_CountriesId",
                        column: x => x.CountriesId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionCountries_CountriesId",
                table: "QuestionCountries",
                column: "CountriesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestionCountries");

            migrationBuilder.DropColumn(
                name: "IsGeneral",
                table: "ConsultationQuestions");
        }
    }
}
