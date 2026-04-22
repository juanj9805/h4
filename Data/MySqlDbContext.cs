using historia_usuario_4.Domain;
using Microsoft.EntityFrameworkCore;

namespace historia_usuario_4.Data;

public class MySqlDbContext : DbContext
{
    public DbSet<Consultation> Consultations { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Pet> Pets { get; set; }

    // TODO: replace with constructor injection via DbContextOptions — DbContext should not own its configuration   
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
        var host = Environment.GetEnvironmentVariable("DB_HOST");
        var database = Environment.GetEnvironmentVariable("DB_DATABASE");
        var user = Environment.GetEnvironmentVariable("DB_USER");
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD");       
        
        var connectionString = $"server={host};database={database};user={user};password={password}";

        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Consultation>(consultation =>
        {
            consultation.Property(ct => ct.Id).IsRequired();
            consultation.Property(ct => ct.IdPet).IsRequired();
            consultation.HasOne(ct => ct.Pet).WithMany(pt => pt.Consultations).HasForeignKey(ct => ct.IdPet);
            consultation.Property(ct => ct.VisitReason).IsRequired();
            consultation.Property(ct => ct.Treatment).IsRequired();
            consultation.Property(ct => ct.Date).IsRequired();
        });

        modelBuilder.Entity<Owner>(owner =>
        {
            owner.Property(ow => ow.Id).IsRequired();
            owner.Property(ow => ow.Name).IsRequired();
            owner.Property(ow => ow.Email).IsRequired();
        });

        modelBuilder.Entity<Pet>(pet =>
        {
            pet.Property(pt => pt.Id).IsRequired();
            pet.HasOne(pt => pt.Owner).WithMany(o => o.Pets).HasForeignKey(pt => pt.IdOwner);
            pet.Property(pt => pt.Name).IsRequired();
        });
    }
}