﻿using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Place_App.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkspaceIdToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add WorkspaceId column as nullable first
            migrationBuilder.AddColumn<int>(
                name: "WorkspaceId",
                table: "Bookings",
                type: "int",
                nullable: true);

            // Populate WorkspaceId from existing OfferPrice data
            migrationBuilder.Sql(@"
                UPDATE b
                SET b.WorkspaceId = so.WorkspaceId
                FROM Bookings b
                INNER JOIN OfferPrices op ON b.PriceId = op.PriceId
                INNER JOIN ServiceOffers so ON op.OfferId = so.OfferId
                WHERE b.PriceId IS NOT NULL
            ");

            // For any remaining bookings without WorkspaceId (shouldn't exist, but safety measure)
            // Set to first workspace as fallback
            migrationBuilder.Sql(@"
                UPDATE Bookings
                SET WorkspaceId = (SELECT TOP 1 WorkspaceId FROM Workspaces)
                WHERE WorkspaceId IS NULL
            ");

            // Now make it NOT NULL
            migrationBuilder.AlterColumn<int>(
                name: "WorkspaceId",
                table: "Bookings",
                type: "int",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_WorkspaceId",
                table: "Bookings",
                column: "WorkspaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Workspaces_WorkspaceId",
                table: "Bookings",
                column: "WorkspaceId",
                principalTable: "Workspaces",
                principalColumn: "WorkspaceId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Workspaces_WorkspaceId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_WorkspaceId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "Bookings");
        }
    }
}

