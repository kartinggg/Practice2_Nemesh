using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RentalPoint.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Deposit = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventoryNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DailyPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EquipmentTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                        column: x => x.EquipmentTypeId,
                        principalTable: "EquipmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "EquipmentTypes",
                columns: new[] { "Id", "Deposit", "Name" },
                values: new object[,]
                {
                    { 1, 1000m, "Намети" },
                    { 2, 500m, "Спальні мішки" },
                    { 3, 700m, "Рюкзаки" }
                });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "Id", "Condition", "DailyPrice", "EquipmentTypeId", "InventoryNumber", "Name" },
                values: new object[,]
                {
                    { 1, "Новий", 250m, 1, "INV-00001", "Намет туристичний" },
                    { 2, "Новий", 300m, 1, "INV-00002", "Намет двомісний" },
                    { 3, "Добрий", 450m, 1, "INV-00003", "Намет сімейний" },
                    { 4, "Новий", 180m, 2, "INV-00004", "Спальний мішок зимовий" },
                    { 5, "Добрий", 120m, 2, "INV-00005", "Спальний мішок літній" },
                    { 6, "Добрий", 100m, 2, "INV-00006", "Спальний мішок дитячий" },
                    { 7, "Новий", 200m, 3, "INV-00007", "Рюкзак туристичний" },
                    { 8, "Добрий", 170m, 3, "INV-00008", "Рюкзак похідний" },
                    { 9, "Задовільний", 150m, 3, "INV-00009", "Рюкзак міський" },
                    { 10, "Новий", 280m, 3, "INV-00010", "Рюкзак великий" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_EquipmentTypeId",
                table: "Equipments",
                column: "EquipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_InventoryNumber",
                table: "Equipments",
                column: "InventoryNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Equipments");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");
        }
    }
}
