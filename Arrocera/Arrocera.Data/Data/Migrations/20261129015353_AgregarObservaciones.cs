using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrocera.Web.Migrations;

/// <inheritdoc />
public partial class _20261129015353_AgregarObservaciones : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Observaciones",
            columns: table => new
            {
                ObservacionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                UnidadMedida = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Observaciones", x => x.ObservacionId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Observaciones");
    }
}
