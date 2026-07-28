using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisaConsultation.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SplitOriginDestinationCountry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsultationSessions_Countries_CountryId",
                table: "ConsultationSessions");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ConsultationSessions",
                newName: "OriginCountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsultationSessions_CountryId",
                table: "ConsultationSessions",
                newName: "IX_ConsultationSessions_OriginCountryId");

            migrationBuilder.AddColumn<Guid>(
                name: "DestinationCountryId",
                table: "ConsultationSessions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ConsultationSessions_DestinationCountryId",
                table: "ConsultationSessions",
                column: "DestinationCountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsultationSessions_Countries_DestinationCountryId",
                table: "ConsultationSessions",
                column: "DestinationCountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsultationSessions_Countries_OriginCountryId",
                table: "ConsultationSessions",
                column: "OriginCountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConsultationSessions_Countries_DestinationCountryId",
                table: "ConsultationSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsultationSessions_Countries_OriginCountryId",
                table: "ConsultationSessions");

            migrationBuilder.DropIndex(
                name: "IX_ConsultationSessions_DestinationCountryId",
                table: "ConsultationSessions");

            migrationBuilder.DropColumn(
                name: "DestinationCountryId",
                table: "ConsultationSessions");

            migrationBuilder.RenameColumn(
                name: "OriginCountryId",
                table: "ConsultationSessions",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_ConsultationSessions_OriginCountryId",
                table: "ConsultationSessions",
                newName: "IX_ConsultationSessions_CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsultationSessions_Countries_CountryId",
                table: "ConsultationSessions",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
