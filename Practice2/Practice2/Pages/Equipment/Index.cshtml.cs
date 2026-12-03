
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalPoint.Models;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class IndexModel : PageModel
    {
        public List<EquipmentModel> Equipments { get; set; } = new();

        public decimal AveragePrice =>
            Equipments.Any()
                ? Equipments.Average(e => e.DailyPrice)
                : 0;

        public int RepairCount =>
            Equipments.Count(e => e.Condition == "Ремонт");

        public void OnGet()
        {
            Equipments = new List<EquipmentModel>
            {
                new() { InventoryNumber = "EQ-001", TypeName = "Намети", Name = "Намет туристичний", DailyPrice = 250, Condition = "Справний" },
                new() { InventoryNumber = "EQ-002", TypeName = "Спальні мішки", Name = "Спальний мішок", DailyPrice = 120, Condition = "Справний" },
                new() { InventoryNumber = "EQ-003", TypeName = "Рюкзаки", Name = "Рюкзак туристичний", DailyPrice = 150, Condition = "Ремонт" },
                new() { InventoryNumber = "EQ-004", TypeName = "Палиці", Name = "Трекінгові палиці", DailyPrice = 80, Condition = "Справний" },
                new() { InventoryNumber = "EQ-005", TypeName = "Каремати", Name = "Каремат", DailyPrice = 60, Condition = "Справний" },
                new() { InventoryNumber = "EQ-006", TypeName = "Намети", Name = "Намет двомісний", DailyPrice = 300, Condition = "Ремонт" },
                new() { InventoryNumber = "EQ-007", TypeName = "Рюкзаки", Name = "Рюкзак похідний", DailyPrice = 180, Condition = "Справний" },
                new() { InventoryNumber = "EQ-008", TypeName = "Ліхтарі", Name = "Ліхтар туристичний", DailyPrice = 90, Condition = "Справний" }
            };
        }
    }
}
