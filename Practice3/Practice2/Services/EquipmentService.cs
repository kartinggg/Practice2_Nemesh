

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RentalPoint.Data;
using RentalPoint.Models;
using System.Net.NetworkInformation;
using RentalPoint.Configuration;
namespace RentalPoint.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EquipmentService> _logger;
        private readonly PagingOptions _pagingOptions;
        private readonly RentalOptions _rentalOptions;

        public EquipmentService(
            AppDbContext context,
            ILogger<EquipmentService> logger,
            IOptions<PagingOptions> pagingOptions,
            IOptions<RentalOptions> rentalOptions)
        {
            _context = context;
            _logger = logger;
            _pagingOptions = pagingOptions.Value;
            _rentalOptions = rentalOptions.Value;
        }

        public int MaxRentalDays => _rentalOptions.MaxRentalDays;

        public async Task<PaginatedList<Equipment>> GetPageAsync(
            string? search,
            string? conditionFilter,
            int? equipmentTypeId,
            string? sortOrder,
            int pageIndex)
        {
            IQueryable<Equipment> query = _context.Equipments
                .Include(e => e.EquipmentType)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.InventoryNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(conditionFilter))
            {
                query = query.Where(e => e.Condition == conditionFilter);
            }

            if (equipmentTypeId.HasValue)
            {
                query = query.Where(e =>
                    e.EquipmentTypeId == equipmentTypeId.Value);
            }

            query = sortOrder switch
            {
                "name" => query.OrderBy(e => e.Name),
                "name_desc" => query.OrderByDescending(e => e.Name),
                "price" => query.OrderBy(e => e.DailyPrice),
                "price_desc" => query.OrderByDescending(e => e.DailyPrice),
                _ => query.OrderBy(e => e.Name)
            };

            return await PaginatedList<Equipment>.CreateAsync(
                query,
                pageIndex,
                _pagingOptions.PageSize);
        }

        public async Task<List<EquipmentType>> GetEquipmentTypesAsync()
        {
            return await _context.EquipmentTypes
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<List<Equipment>> GetAllAsync()
        {
            return await _context.Equipments
                .Include(e => e.EquipmentType)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            var equipment = await _context.Equipments
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                _logger.LogWarning(
                    "Спорядження з ID {EquipmentId} не знайдено", id);
            }

            return equipment;
        }

        public async Task<bool> AddAsync(Equipment equipment)
        {
            bool exists = await _context.Equipments
                .AnyAsync(e => e.InventoryNumber == equipment.InventoryNumber);

            if (exists)
            {
                _logger.LogWarning(
                    "Дубльований інвентарний номер {InventoryNumber}",
                    equipment.InventoryNumber);
                return false;
            }

            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Додано спорядження {EquipmentName}, ID {EquipmentId}",
                equipment.Name, equipment.Id);

            return true;
        }

        public async Task<bool> UpdateAsync(Equipment equipment)
        {
            var existing = await _context.Equipments
                .FirstOrDefaultAsync(e => e.Id == equipment.Id);

            if (existing == null)
            {
                _logger.LogWarning(
                    "Не вдалося оновити: спорядження ID {EquipmentId} не знайдено",
                    equipment.Id);
                return false;
            }

            bool duplicate = await _context.Equipments.AnyAsync(e =>
                e.InventoryNumber == equipment.InventoryNumber &&
                e.Id != equipment.Id);

            if (duplicate)
            {
                _logger.LogWarning(
                    "Дубльований інвентарний номер {InventoryNumber}",
                    equipment.InventoryNumber);
                return false;
            }

            existing.InventoryNumber = equipment.InventoryNumber;
            existing.Name = equipment.Name;
            existing.DailyPrice = equipment.DailyPrice;
            existing.Condition = equipment.Condition;
            existing.EquipmentTypeId = equipment.EquipmentTypeId;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Оновлено спорядження ID {EquipmentId}", equipment.Id);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment == null)
            {
                _logger.LogWarning(
                    "Не вдалося видалити: спорядження ID {EquipmentId} не знайдено",
                    id);
                return false;
            }

            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Видалено спорядження ID {EquipmentId}", id);

            return true;
        }
    }
}
