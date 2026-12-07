using Microsoft.EntityFrameworkCore;
using RentalPoint.Models;

namespace RentalPoint.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentType> EquipmentTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Equipment>()
    .Property(e => e.DailyPrice)
    .HasPrecision(10, 2);

            modelBuilder.Entity<EquipmentType>()
                .Property(t => t.Deposit)
                .HasPrecision(10, 2);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Equipment>()
                .HasIndex(e => e.InventoryNumber)
                .IsUnique();

            modelBuilder.Entity<Equipment>()
                .HasOne(e => e.EquipmentType)
                .WithMany(t => t.Equipments)
                .HasForeignKey(e => e.EquipmentTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EquipmentType>().HasData(
                new EquipmentType { Id = 1, Name = "Намети", Deposit = 1000 },
                new EquipmentType { Id = 2, Name = "Спальні мішки", Deposit = 500 },
                new EquipmentType { Id = 3, Name = "Рюкзаки", Deposit = 700 }
            );

            modelBuilder.Entity<Equipment>().HasData(
                new Equipment { Id = 1, InventoryNumber = "INV-00001", Name = "Намет туристичний", DailyPrice = 250, Condition = "Новий", EquipmentTypeId = 1 },
                new Equipment { Id = 2, InventoryNumber = "INV-00002", Name = "Намет двомісний", DailyPrice = 300, Condition = "Новий", EquipmentTypeId = 1 },
                new Equipment { Id = 3, InventoryNumber = "INV-00003", Name = "Намет сімейний", DailyPrice = 450, Condition = "Добрий", EquipmentTypeId = 1 },
                new Equipment { Id = 4, InventoryNumber = "INV-00004", Name = "Спальний мішок зимовий", DailyPrice = 180, Condition = "Новий", EquipmentTypeId = 2 },
                new Equipment { Id = 5, InventoryNumber = "INV-00005", Name = "Спальний мішок літній", DailyPrice = 120, Condition = "Добрий", EquipmentTypeId = 2 },
                new Equipment { Id = 6, InventoryNumber = "INV-00006", Name = "Спальний мішок дитячий", DailyPrice = 100, Condition = "Добрий", EquipmentTypeId = 2 },
                new Equipment { Id = 7, InventoryNumber = "INV-00007", Name = "Рюкзак туристичний", DailyPrice = 200, Condition = "Новий", EquipmentTypeId = 3 },
                new Equipment { Id = 8, InventoryNumber = "INV-00008", Name = "Рюкзак похідний", DailyPrice = 170, Condition = "Добрий", EquipmentTypeId = 3 },
                new Equipment { Id = 9, InventoryNumber = "INV-00009", Name = "Рюкзак міський", DailyPrice = 150, Condition = "Задовільний", EquipmentTypeId = 3 },
                new Equipment { Id = 10, InventoryNumber = "INV-00010", Name = "Рюкзак великий", DailyPrice = 280, Condition = "Новий", EquipmentTypeId = 3 }
            );
        }
    }
}