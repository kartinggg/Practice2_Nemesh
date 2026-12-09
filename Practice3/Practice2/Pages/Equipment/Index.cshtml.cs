
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        private const int PageSize = 5;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ConditionFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? EquipmentTypeId { get; set; }

        public SelectList EquipmentTypeOptions { get; set; } = default!;

        public string? CurrentSort { get; set; }
        public string NameSort { get; set; } = "";
        public string PriceSort { get; set; } = "";

        public PaginatedList<EquipmentModel> Equipments { get; set; }
            = default!;

        public int FoundCount { get; set; }

        public decimal AveragePrice =>
            Equipments.Any() ? Equipments.Average(e => e.DailyPrice) : 0;

        public int RepairCount =>
            Equipments.Count(e => e.Condition == "Ремонт");

        public async Task OnGetAsync(string? sortOrder, int? pageIndex)
        {
            CurrentSort = sortOrder;

            NameSort = sortOrder == "name_desc" ? "name" : "name_desc";
            PriceSort = sortOrder == "price_desc" ? "price" : "price_desc";

            EquipmentTypeOptions = new SelectList(
                await _context.EquipmentTypes
                    .OrderBy(t => t.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                EquipmentTypeId);

            IQueryable<EquipmentModel> query = _context.Equipments
                .Include(e => e.EquipmentType)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(e =>
                    e.Name.Contains(Search) ||
                    e.InventoryNumber.Contains(Search));
            }

            if (!string.IsNullOrWhiteSpace(ConditionFilter))
            {
                query = query.Where(e =>
                    e.Condition == ConditionFilter);
            }

            if (EquipmentTypeId.HasValue)
            {
                query = query.Where(e =>
                    e.EquipmentTypeId == EquipmentTypeId);
            }

            query = sortOrder switch
            {
                "name" => query.OrderBy(e => e.Name),
                "name_desc" => query.OrderByDescending(e => e.Name),
                "price" => query.OrderBy(e => e.DailyPrice),
                "price_desc" => query.OrderByDescending(e => e.DailyPrice),
                _ => query.OrderBy(e => e.Name)
            };

            FoundCount = await query.CountAsync();

            Equipments = await PaginatedList<EquipmentModel>.CreateAsync(
                query,
                pageIndex ?? 1,
                PageSize);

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

