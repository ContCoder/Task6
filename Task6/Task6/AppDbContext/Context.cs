using Microsoft.EntityFrameworkCore;
using Task6.Models;

namespace Task6.AppDbContext
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Presentation> Presentations { get; set; }
        public DbSet<Slide> Slides { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Presentation>(entity =>
            {
                entity.HasKey(e => e.Id); 
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Slide>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.PresentationId, e.Order }).IsUnique();
                entity.Property(e => e.LastModified).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.Presentation)
                    .WithMany(e => e.Slides)
                    .HasForeignKey(e => e.PresentationId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.JoinedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.Role).HasConversion<string>();

                entity.HasOne(e => e.Presentation)
                    .WithMany(e => e.ConnectedUsers)
                    .HasForeignKey(e => e.PresentationId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
