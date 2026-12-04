
using System.Collections.Generic;
using System.Linq;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Models
{
    public static class EquipmentStore
    {
        private static readonly List<EquipmentModel> _equipments = new()
        {
            new() { Id = 1, InventoryNumber = "EQ-001", TypeName = "Намети", Name = "Намет туристичний", DailyPrice = 250, Condition = "Справний" },
            new() { Id = 2, InventoryNumber = "EQ-002", TypeName = "Спальні мішки", Name = "Спальний мішок", DailyPrice = 120, Condition = "Справний" },
            new() { Id = 3, InventoryNumber = "EQ-003", TypeName = "Рюкзаки", Name = "Рюкзак туристичний", DailyPrice = 150, Condition = "Ремонт" },
            new() { Id = 4, InventoryNumber = "EQ-004", TypeName = "Палиці", Name = "Трекінгові палиці", DailyPrice = 80, Condition = "Справний" },
            new() { Id = 5, InventoryNumber = "EQ-005", TypeName = "Каремати", Name = "Каремат", DailyPrice = 60, Condition = "Справний" },
            new() { Id = 6, InventoryNumber = "EQ-006", TypeName = "Намети", Name = "Намет двомісний", DailyPrice = 300, Condition = "Ремонт" },
            new() { Id = 7, InventoryNumber = "EQ-007", TypeName = "Рюкзаки", Name = "Рюкзак похідний", DailyPrice = 180, Condition = "Справний" },
            new() { Id = 8, InventoryNumber = "EQ-008", TypeName = "Ліхтарі", Name = "Ліхтар туристичний", DailyPrice = 90, Condition = "Справний" }
        };

        public static List<EquipmentModel> GetAll()
        {
            return _equipments;
        }

        public static EquipmentModel? Find(int id)
        {
            return _equipments.FirstOrDefault(e => e.Id == id);
        }

        public static void Add(EquipmentModel equipment)
        {
            equipment.Id = _equipments.Any()
                ? _equipments.Max(e => e.Id) + 1
                : 1;

            _equipments.Add(equipment);
        }

        public static void Remove(int id)
        {
            var equipment = Find(id);

            if (equipment != null)
            {
                _equipments.Remove(equipment);
            }
        }
    }
}