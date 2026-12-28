using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolPaymentSystem.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeletePaymentsAndPartialFeePayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeleteReason",
                table: "Payment",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Payment",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedById",
                table: "Payment",
                type: "varchar(450)",
                maxLength: 450,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Payment",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            ReplaceIndex(migrationBuilder, "TripPaymentRecord", "TripSettingId", unique: false);
            ReplaceIndex(migrationBuilder, "RegistrationFeePayment", "TermId", unique: false);
            ReplaceIndex(migrationBuilder, "AdmissionFeePayment", "AcademicYearId", unique: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteReason",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "DeletedById",
                table: "Payment");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Payment");

            ReplaceIndex(migrationBuilder, "TripPaymentRecord", "TripSettingId", unique: true);
            ReplaceIndex(migrationBuilder, "RegistrationFeePayment", "TermId", unique: true);
            ReplaceIndex(migrationBuilder, "AdmissionFeePayment", "AcademicYearId", unique: true);
        }

        // MySQL will not drop an index that a foreign key depends on, and each of
        // these composite indexes is what backs the StudentId foreign key. A temporary
        // StudentId index covers the key while the composite index is rebuilt.
        private static void ReplaceIndex(
            MigrationBuilder migrationBuilder, string table, string secondColumn, bool unique)
        {
            var index = $"IX_{table}_StudentId_{secondColumn}";
            var temporary = $"IX_{table}_StudentId_Temp";

            migrationBuilder.CreateIndex(name: temporary, table: table, column: "StudentId");
            migrationBuilder.DropIndex(name: index, table: table);
            migrationBuilder.CreateIndex(
                name: index, table: table,
                columns: new[] { "StudentId", secondColumn }, unique: unique);
            migrationBuilder.DropIndex(name: temporary, table: table);
        }
    }
}
