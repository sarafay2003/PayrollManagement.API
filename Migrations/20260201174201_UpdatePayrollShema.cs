using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayrollManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePayrollShema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Allowances",
                table: "Payrolls");

            migrationBuilder.RenameColumn(
                name: "IsPaid",
                table: "Payrolls",
                newName: "IsFinalized");

            migrationBuilder.RenameColumn(
                name: "Deductions",
                table: "Payrolls",
                newName: "Deduction");

            migrationBuilder.RenameColumn(
                name: "BasicSalary",
                table: "Payrolls",
                newName: "BaseSalary");

            migrationBuilder.AddColumn<int>(
                name: "AbsentDays",
                table: "Payrolls",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbsentDays",
                table: "Payrolls");

            migrationBuilder.RenameColumn(
                name: "IsFinalized",
                table: "Payrolls",
                newName: "IsPaid");

            migrationBuilder.RenameColumn(
                name: "Deduction",
                table: "Payrolls",
                newName: "Deductions");

            migrationBuilder.RenameColumn(
                name: "BaseSalary",
                table: "Payrolls",
                newName: "BasicSalary");

            migrationBuilder.AddColumn<decimal>(
                name: "Allowances",
                table: "Payrolls",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
