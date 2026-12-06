using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrocera.Web.Migrations;

/// <inheritdoc />
public partial class _20261129230029_CambiosPruebas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ComentarioGeneral",
            table: "PruebasLaboratorio");

        migrationBuilder.DropColumn(
            name: "Impurezas",
            table: "PruebasLaboratorio");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ComentarioGeneral",
            table: "PruebasLaboratorio",
            type: "nvarchar(1000)",
            maxLength: 1000,
            nullable: true);

        migrationBuilder.AddColumn<double>(
            name: "Impurezas",
            table: "PruebasLaboratorio",
            type: "float",
            nullable: false,
            defaultValue: 0.0);
    }
}
