using Microsoft.EntityFrameworkCore;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public class CoworkingContext : DbContext
    {
        public CoworkingContext(DbContextOptions<CoworkingContext> options) : base(options)
        {
        }
        
        public DbSet<Workspace> Workspaces { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<WorkspaceEquipment> WorkspaceEquipment { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<EventLog> EventLogs { get; set; }
        public DbSet<ContactPerson> ContactPersons { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связи Workspace-Equipment (многие-ко-многим)
            modelBuilder.Entity<WorkspaceEquipment>()
                .HasKey(we => new { we.WorkspaceId, we.EquipmentId });
                
            modelBuilder.Entity<WorkspaceEquipment>()
                .HasOne(we => we.Workspace)
                .WithMany(w => w.WorkspaceEquipments)
                .HasForeignKey(we => we.WorkspaceId);
                
            modelBuilder.Entity<WorkspaceEquipment>()
                .HasOne(we => we.Equipment)
                .WithMany(e => e.WorkspaceEquipments)
                .HasForeignKey(we => we.EquipmentId);
            
            // Настройка точности для десятичных полей
            modelBuilder.Entity<Workspace>()
                .Property(w => w.CostPerHour)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalCost)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);
            
            // Настройка индекса для предотвращения двойного бронирования
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.WorkspaceId, b.StartDateTime, b.EndDateTime })
                .IsUnique(false); // Индекс для оптимизации поиска
            
            // Другие настройки связей будут автоматически определены EF Core
        }
    }
}