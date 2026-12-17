using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Models;
namespace StarlingHome.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Accommodation> Accommodations => Set<Accommodation>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<KnowledgeDocument> KnowledgeDocuments => Set<KnowledgeDocument>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasPostgresExtension("vector");
        b.Entity<Accommodation>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<Accommodation>().Property(x => x.MonthlyFrom).HasPrecision(12,2);
        b.Entity<Accommodation>().Property(x => x.Embedding).HasColumnType("vector(768)");
        b.Entity<Accommodation>()
            .HasIndex(x => x.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops")
            .HasStorageParameter("m", 16)
            .HasStorageParameter("ef_construction", 64);
        b.Entity<RoomType>().Property(x => x.MonthlyRent).HasPrecision(12,2);
        b.Entity<RoomType>().Property(x => x.Embedding).HasColumnType("vector(768)");
        b.Entity<RoomType>()
            .HasIndex(x => x.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops")
            .HasStorageParameter("m", 16)
            .HasStorageParameter("ef_construction", 64);
        b.Entity<RoomType>().HasOne(x => x.Accommodation).WithMany(x => x.RoomTypes).HasForeignKey(x => x.AccommodationId);
        b.Entity<Enquiry>().HasIndex(x => x.CreatedAt);
        b.Entity<Booking>().Property(x => x.MonthlyRent).HasPrecision(12,2);
        b.Entity<Booking>().HasOne(x => x.Enquiry).WithMany().HasForeignKey(x => x.EnquiryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Booking>().HasOne(x => x.RoomType).WithMany().HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Booking>().HasIndex(x => new { x.RoomTypeId, x.CheckIn, x.CheckOut });
        b.Entity<Payment>().Property(x => x.Amount).HasPrecision(12,2);
        b.Entity<Payment>().HasOne(x => x.Booking).WithMany(x => x.Payments).HasForeignKey(x => x.BookingId);
    }
}
