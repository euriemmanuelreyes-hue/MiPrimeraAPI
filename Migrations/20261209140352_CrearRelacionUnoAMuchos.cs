using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiPrimeraApi.Migrations
{
    /// <inheritdoc />
    public partial class CrearRelacionUnoAMuchos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PatientName",
                table: "Appointments");

            migrationBuilder.AddColumn<Guid>(
                name: "Uuid",
                table: "Pacientes",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AlterColumn<Guid>(
                name: "Uuid",
                table: "Appointments",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<int>(
                name: "PacienteId",
                table: "Appointments",
                type: "integer",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_Uuid",
                table: "Pacientes",
                column: "Uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PacienteId",
                table: "Appointments",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Uuid",
                table: "Appointments",
                column: "Uuid",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Pacientes_PacienteId",
                table: "Appointments",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Pacientes_PacienteId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_Uuid",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_PacienteId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Uuid",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "Uuid",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "PacienteId",
                table: "Appointments");

            migrationBuilder.AlterColumn<Guid>(
                name: "Uuid",
                table: "Appointments",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldDefaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<string>(
                name: "PatientName",
                table: "Appointments",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
