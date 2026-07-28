using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisaConsultation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConsultationSubmissionLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsultationSubmissionLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsGuest = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultationSubmissionLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationSubmissionLogs_CompletedAt",
                table: "ConsultationSubmissionLogs",
                column: "CompletedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsultationSubmissionLogs");
        }
    }
}
