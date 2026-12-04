
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalPoint.Models;
using System.Text;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public List<EquipmentModel> Equipments { get; set; } = new();

        public decimal AveragePrice =>
            Equipments.Any() ? Equipments.Average(e => e.DailyPrice) : 0;

        public int RepairCount =>
            Equipments.Count(e => e.Condition == "Ремонт");

        public void OnGet()
        {
            Equipments = EquipmentStore.GetAll();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                Equipments = Equipments
                    .Where(e => e.Name.Contains(Search, StringComparison.OrdinalIgnoreCase)
                             || e.TypeName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                             || e.InventoryNumber.Contains(Search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        public IActionResult OnPostDelete(int id)
        {
            EquipmentStore.Remove(id);
            TempData["SuccessMessage"] = "Спорядження успішно видалено!";
            return RedirectToPage();
        }
        public IActionResult OnGetExport()
        {
            var equipments = EquipmentStore.GetAll();

            var csv = new StringBuilder();
            csv.AppendLine("ID;Інвентарний номер;Тип;Назва;Ціна за день;Стан");

            foreach (var item in equipments)
            {
                csv.AppendLine(
                    $"{item.Id};{item.InventoryNumber};{item.TypeName};{item.Name};{item.DailyPrice};{item.Condition}"
                );
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(bytes, "text/csv", "Equipment.csv");
        }
    }
}