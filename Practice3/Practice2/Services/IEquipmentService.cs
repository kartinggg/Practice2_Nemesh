

using RentalPoint.Models;

namespace RentalPoint.Services
{
    public interface IEquipmentService
    {
        Task<PaginatedList<Equipment>> GetPageAsync(
            string? search,
            string? conditionFilter,
            int? equipmentTypeId,
            string? sortOrder,
            int pageIndex);

        Task<List<EquipmentType>> GetEquipmentTypesAsync();

        Task<List<Equipment>> GetAllAsync();

        Task<Equipment?> GetByIdAsync(int id);

        Task<bool> AddAsync(Equipment equipment);

        Task<bool> UpdateAsync(Equipment equipment);

        Task<bool> DeleteAsync(int id);

        int MaxRentalDays { get; }
    }
}
