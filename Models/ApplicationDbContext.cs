using System.Data.Entity;
using vanrise_internship.Models;

namespace vanrise_internship.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection") { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<PhoneNumber> PhoneNumbers { get; set; }
        public DbSet<PhoneReservation> PhoneReservations { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Map properties to exact database column names
            modelBuilder.Entity<PhoneNumber>()
                .Property(p => p.ClientId)
                .HasColumnName("ClientID");

            modelBuilder.Entity<PhoneReservation>()
                .Property(p => p.ClientID)
                .HasColumnName("ClientID");

            modelBuilder.Entity<PhoneReservation>()
                .Property(p => p.PhoneNumberID)
                .HasColumnName("PhoneNumberID");

            base.OnModelCreating(modelBuilder);
        }
    }
}
