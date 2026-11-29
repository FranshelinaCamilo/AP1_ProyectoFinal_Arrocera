using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrocera.Web.Migrations;

/// <inheritdoc />
public partial class _20261129202515_CategoriasArrozArreglo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "PartiduraMinima",
            table: "CategoriasArroz",
            type: "float",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)");

        migrationBuilder.AlterColumn<double>(
            name: "PartiduraMaxima",
            table: "CategoriasArroz",
            type: "float",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "PartiduraMinima",
            table: "CategoriasArroz",
            type: "decimal(18,2)",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "float");

        migrationBuilder.AlterColumn<decimal>(
            name: "PartiduraMaxima",
            table: "CategoriasArroz",
            type: "decimal(18,2)",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "float");
    }
}
