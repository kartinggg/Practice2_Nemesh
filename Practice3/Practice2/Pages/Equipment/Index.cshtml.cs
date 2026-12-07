
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Models;
using System.Text;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public List<EquipmentModel> Equipments { get; set; } = new();

        public decimal AveragePrice =>
            Equipments.Any() ? Equipments.Average(e => e.DailyPrice) : 0;

        public int RepairCount =>
            Equipments.Count(e => e.Condition == "Ремонт");

        public async Task OnGetAsync()
        {
            var query = _context.Equipments
                .Include(e => e.EquipmentType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(e =>
                    e.Name.Contains(Search) ||
                    e.InventoryNumber.Contains(Search) ||
                    e.EquipmentType!.Name.Contains(Search));
            }

            Equipments = await query
                .OrderBy(e => e.Id)
                .ToListAsync();

            foreach (var item in Equipments)
            {
                item.TypeName = item.EquipmentType?.Name ?? "";
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment == null)
                return NotFound();

            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Спорядження успішно видалено!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            var equipments = await _context.Equipments
                .Include(e => e.EquipmentType)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("ID;Інвентарний номер;Тип;Назва;Ціна за день;Стан");

            foreach (var item in equipments)
            {
                csv.AppendLine(
                    $"{item.Id};{item.InventoryNumber};{item.EquipmentType?.Name};{item.Name};{item.DailyPrice};{item.Condition}"
                );
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(bytes, "text/csv", "Equipment.csv");
        }
    }
}
