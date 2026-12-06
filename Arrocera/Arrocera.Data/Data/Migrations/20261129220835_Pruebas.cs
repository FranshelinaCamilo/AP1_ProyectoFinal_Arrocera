using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrocera.Web.Migrations;

/// <inheritdoc />
public partial class _20261129220835_Pruebas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PruebasLaboratorio",
            columns: table => new
            {
                PruebaLaboratorioId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketPesajeId = table.Column<int>(type: "int", nullable: false),
                AnalistaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CategoriaArrozId = table.Column<int>(type: "int", nullable: false),
                FechaHoraPrueba = table.Column<DateTime>(type: "datetime2", nullable: false),
                PesoMuestraInicial = table.Column<double>(type: "float", nullable: false),
                PesoMuestraFinal = table.Column<double>(type: "float", nullable: false),
                HumedadInicial = table.Column<double>(type: "float", nullable: false),
                HumedadFinal = table.Column<double>(type: "float", nullable: false),
                PesoSeco = table.Column<double>(type: "float", nullable: false),
                PorcentajeSeco = table.Column<double>(type: "float", nullable: false),
                Impurezas = table.Column<double>(type: "float", nullable: false),
                Integral = table.Column<double>(type: "float", nullable: false),
                Natural = table.Column<double>(type: "float", nullable: false),
                Entero = table.Column<double>(type: "float", nullable: false),
                Rotura = table.Column<double>(type: "float", nullable: false),
                Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ComentarioGeneral = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PruebasLaboratorio", x => x.PruebaLaboratorioId);
                table.ForeignKey(
                    name: "FK_PruebasLaboratorio_AspNetUsers_AnalistaId",
                    column: x => x.AnalistaId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PruebasLaboratorio_CategoriasArroz_CategoriaArrozId",
                    column: x => x.CategoriaArrozId,
                    principalTable: "CategoriasArroz",
                    principalColumn: "CategoriaArrozId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PruebasLaboratorio_TicketsPesaje_TicketPesajeId",
                    column: x => x.TicketPesajeId,
                    principalTable: "TicketsPesaje",
                    principalColumn: "TicketPesajeId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PruebasLaboratorioDetalle",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PruebaLaboratorioId = table.Column<int>(type: "int", nullable: false),
                ObservacionId = table.Column<int>(type: "int", nullable: false),
                Cantidad = table.Column<double>(type: "float", nullable: false),
                Total = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PruebasLaboratorioDetalle", x => x.Id);
                table.ForeignKey(
                    name: "FK_PruebasLaboratorioDetalle_Observaciones_ObservacionId",
                    column: x => x.ObservacionId,
                    principalTable: "Observaciones",
                    principalColumn: "ObservacionId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PruebasLaboratorioDetalle_PruebasLaboratorio_PruebaLaboratorioId",
                    column: x => x.PruebaLaboratorioId,
                    principalTable: "PruebasLaboratorio",
                    principalColumn: "PruebaLaboratorioId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PruebasLaboratorio_AnalistaId",
            table: "PruebasLaboratorio",
            column: "AnalistaId");

        migrationBuilder.CreateIndex(
            name: "IX_PruebasLaboratorio_CategoriaArrozId",
            table: "PruebasLaboratorio",
            column: "CategoriaArrozId");

        migrationBuilder.CreateIndex(
            name: "IX_PruebasLaboratorio_TicketPesajeId",
            table: "PruebasLaboratorio",
            column: "TicketPesajeId");

        migrationBuilder.CreateIndex(
            name: "IX_PruebasLaboratorioDetalle_ObservacionId",
            table: "PruebasLaboratorioDetalle",
            column: "ObservacionId");

        migrationBuilder.CreateIndex(
            name: "IX_PruebasLaboratorioDetalle_PruebaLaboratorioId",
            table: "PruebasLaboratorioDetalle",
            column: "PruebaLaboratorioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PruebasLaboratorioDetalle");

        migrationBuilder.DropTable(
            name: "PruebasLaboratorio");
    }
}
