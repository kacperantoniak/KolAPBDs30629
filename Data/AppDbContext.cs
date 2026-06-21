using Kol.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kol.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<VisitService> VisitServices { get; set; }


        protected AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        //do seedowania przykladowych danych, warto ale czas (po kazdej edycji trzeba dodac migracje i update)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasData(new List<Client>()
        {
            new Client() { Id = 1, FirstName = "John", LastName = "Doe", BirthDate = DateTime.Now },
            new Client() { Id = 2, FirstName = "Jane", LastName = "Doe", BirthDate = DateTime.Now },
            new Client() { Id = 3, FirstName = "Julie", LastName = "Doe", BirthDate = DateTime.Now },
        });

            modelBuilder.Entity<Visit>().HasData(new List<Visit>()
        {
            new Visit() { ClientId = 1, Date = DateTime.Now, MechanicId = 1, VisitId = 1 },
        });

            modelBuilder.Entity<Mechanic>().HasData(new List<Mechanic>()
        {
            new Mechanic() {FirstName = "aaa", Id = 1, LastName ="bbb", LicenceNumber = "CWL"},
        });
            modelBuilder.Entity<VisitService>().HasData(new List<VisitService>()
        {
            new VisitService() {ServiceId = 1, VisitId = 1, ServiceFee = 2.5m},
        });

            base.OnModelCreating(modelBuilder);
        }
    }
}
