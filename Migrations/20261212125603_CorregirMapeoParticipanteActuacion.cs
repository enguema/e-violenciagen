using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace e_violenciagen.Migrations
{
    /// <inheritdoc />
    public partial class CorregirMapeoParticipanteActuacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActuacionesParticipantes_AspNetUsers_UsuarioId1",
                table: "ActuacionesParticipantes");

            migrationBuilder.DropForeignKey(
                name: "FK_ActuacionesParticipantes_PersonasInstituciones_UsuarioId",
                table: "ActuacionesParticipantes");

            migrationBuilder.DropIndex(
                name: "IX_ActuacionesParticipantes_UsuarioId1",
                table: "ActuacionesParticipantes");

            migrationBuilder.DropColumn(
                name: "UsuarioId1",
                table: "ActuacionesParticipantes");

            migrationBuilder.AddForeignKey(
                name: "FK_ActuacionesParticipantes_AspNetUsers_UsuarioId",
                table: "ActuacionesParticipantes",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActuacionesParticipantes_AspNetUsers_UsuarioId",
                table: "ActuacionesParticipantes");

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioId1",
                table: "ActuacionesParticipantes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ActuacionesParticipantes_UsuarioId1",
                table: "ActuacionesParticipantes",
                column: "UsuarioId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ActuacionesParticipantes_AspNetUsers_UsuarioId1",
                table: "ActuacionesParticipantes",
                column: "UsuarioId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ActuacionesParticipantes_PersonasInstituciones_UsuarioId",
                table: "ActuacionesParticipantes",
                column: "UsuarioId",
                principalTable: "PersonasInstituciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
