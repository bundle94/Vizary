using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisaConsultation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCountriesToSubmissionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DestinationCountryId",
                table: "ConsultationSubmissionLogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OriginCountryId",
                table: "ConsultationSubmissionLogs",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationSubmissionLogs_DestinationCountryId",
                table: "ConsultationSubmissionLogs",
                column: "DestinationCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationSubmissionLogs_OriginCountryId",
                table: "ConsultationSubmissionLogs",
                column: "OriginCountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsultationSubmissionLogs_Countries_DestinationCountryId",
                table: "ConsultationSubmissionLogs",
                column: "DestinationCountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsultationSubmissionLogs_Countries_OriginCountryId",
                table: "ConsultationSubmissionLogs",
                column: "OriginCountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsultationSubmissionLogs_Countries_DestinationCountryId",
                table: "ConsultationSubmissionLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsultationSubmissionLogs_Countries_OriginCountryId",
                table: "ConsultationSubmissionLogs");

            migrationBuilder.DropIndex(
                name: "IX_ConsultationSubmissionLogs_DestinationCountryId",
                table: "ConsultationSubmissionLogs");

            migrationBuilder.DropIndex(
                name: "IX_ConsultationSubmissionLogs_OriginCountryId",
                table: "ConsultationSubmissionLogs");

            migrationBuilder.DropColumn(
                name: "DestinationCountryId",
                table: "ConsultationSubmissionLogs");

            migrationBuilder.DropColumn(
                name: "OriginCountryId",
                table: "ConsultationSubmissionLogs");
        }
    }
}
