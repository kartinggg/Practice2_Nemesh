
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentalPoint.Models;
using RentalPoint.Services;
using System.Text;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class IndexModel : PageModel
    {
        private readonly IEquipmentService _equipmentService;
        public int MaxRentalDays => _equipmentService.MaxRentalDays;

        public IndexModel(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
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
            Equipments?.Any() == true
                ? Equipments.Average(e => e.DailyPrice)
                : 0;

        public int RepairCount =>
            Equipments?.Count(e => e.Condition == "Ремонт") ?? 0;

        public async Task OnGetAsync(string? sortOrder, int? pageIndex)
        {
            CurrentSort = sortOrder;

            NameSort = sortOrder == "name_desc" ? "name" : "name_desc";
            PriceSort = sortOrder == "price_desc" ? "price" : "price_desc";

            var types = await _equipmentService.GetEquipmentTypesAsync();

            EquipmentTypeOptions = new SelectList(
                types,
                "Id",
                "Name",
                EquipmentTypeId);

            Equipments = await _equipmentService.GetPageAsync(
                Search,
                ConditionFilter,
                EquipmentTypeId,
                sortOrder,
                pageIndex ?? 1);

            FoundCount = Equipments.TotalCount;

            foreach (var item in Equipments)
            {
                item.TypeName = item.EquipmentType?.Name ?? "";
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            bool deleted = await _equipmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Спорядження успішно видалено!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetExportAsync()
        {
            var equipments = await _equipmentService.GetAllAsync();

            var csv = new StringBuilder();
            csv.AppendLine("ID;Інвентарний номер;Тип;Назва;Ціна за день;Стан");

            foreach (var item in equipments)
            {
                csv.AppendLine(
                    $"{item.Id};{item.InventoryNumber};{item.EquipmentType?.Name};{item.Name};{item.DailyPrice};{item.Condition}");
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            return File(bytes, "text/csv", "Equipment.csv");
        }
    }
}
