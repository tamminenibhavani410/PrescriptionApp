using Microsoft.EntityFrameworkCore;

namespace PrescriptionApp.Models
{
    public class PrescriptionDbContext : DbContext
    {
        public PrescriptionDbContext(DbContextOptions<PrescriptionDbContext> options)
            : base(options)
        { }

        public DbSet<Prescription> Prescription { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prescription>().HasData(
                new Prescription
                {
                    PrescriptionId = 1,
                    MedicationName = "Atorvastatin",
                    FillStatus = "New",
                    Cost = "19.99",
                    RequestTime = DateTime.Parse("2025-09-20T10:30:00")
                },
                new Prescription
                {
                    PrescriptionId = 2,
                    MedicationName = "Lisinopril",
                    FillStatus = "Filled",
                    Cost = "12.49",
                    RequestTime = DateTime.Parse("2025-09-18T14:15:00")
                },
                new Prescription
                {
                    PrescriptionId = 3,
                    MedicationName = "Metformin",
                    FillStatus = "Pending",
                    Cost = "9.75",
                    RequestTime = DateTime.Parse("2025-09-15T09:45:00")
                },
                new Prescription
                {
                    PrescriptionId = 4,
                    MedicationName = "Amlodipine",
                    FillStatus = "New",
                    Cost = "15.00",
                    RequestTime = DateTime.Parse("2025-09-21T11:00:00")
                }
            );
        }
    }

}
