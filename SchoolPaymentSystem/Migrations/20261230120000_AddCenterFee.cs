using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SchoolPaymentSystem.Data;

#nullable disable

namespace SchoolPaymentSystem.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230120000_AddCenterFee")]
public partial class AddCenterFee : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "CenterAmount",
            table: "RegistrationFeeSetting",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CenterAmount",
            table: "RegistrationFeeSetting");
    }
}