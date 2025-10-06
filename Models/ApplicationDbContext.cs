using System.Data.Entity;

namespace vanrise_internship.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<PhoneNumber> PhoneNumbers { get; set; }
        public DbSet<PhoneReservation> PhoneReservations { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // PhoneReservation -> Client (FK: ClientID)
            modelBuilder.Entity<PhoneReservation>()
                .HasRequired(r => r.Client)
                .WithMany()
                .HasForeignKey(r => r.ClientID)
                .WillCascadeOnDelete(false);

            // PhoneReservation -> PhoneNumber (FK: PhoneNumberID)
            modelBuilder.Entity<PhoneReservation>()
                .HasRequired(r => r.PhoneNumber)
                .WithMany(p => p.PhoneReservations)
                .HasForeignKey(r => r.PhoneNumberID)
                .WillCascadeOnDelete(false);

            // Your DB PhoneNumbers table has NO ClientID column -> ignore these props
            modelBuilder.Entity<PhoneNumber>()
                .Ignore(p => p.ClientId)
                .Ignore(p => p.Client);

            base.OnModelCreating(modelBuilder);
        }
    }
}

