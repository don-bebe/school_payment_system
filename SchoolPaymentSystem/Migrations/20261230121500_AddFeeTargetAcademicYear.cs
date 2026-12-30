using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SchoolPaymentSystem.Data;

#nullable disable

namespace SchoolPaymentSystem.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230121500_AddFeeTargetAcademicYear")]
public partial class AddFeeTargetAcademicYear : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "FeeAcademicYearId",
            table: "PaymentBreakdown",
            type: "int",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FeeAcademicYearId",
            table: "PaymentBreakdown");
    }
}