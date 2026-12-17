using Pgvector;

namespace StarlingHome.Api.Models;
public class Accommodation {
    public Guid Id { get; set; } = Guid.NewGuid(); public string Name { get; set; } = "";
    public string Slug { get; set; } = ""; public string Description { get; set; } = "";
    public string Address { get; set; } = ""; public string Location { get; set; } = "";
    public string? Phone { get; set; } public string? Email { get; set; }
    public decimal MonthlyFrom { get; set; } public bool IsPublished { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Vector? Embedding { get; set; }
    public List<RoomType> RoomTypes { get; set; } = [];
}
public class RoomType {
    public Guid Id { get; set; } = Guid.NewGuid(); public Guid AccommodationId { get; set; }
    public Accommodation? Accommodation { get; set; } public string Name { get; set; } = "";
    public string Description { get; set; } = ""; public decimal MonthlyRent { get; set; }
    public int TotalCapacity { get; set; } public bool IsActive { get; set; } = true;
    public Vector? Embedding { get; set; }
    public string? EmbeddingSourceHash { get; set; }
}
public class Enquiry {
    public Guid Id { get; set; } = Guid.NewGuid(); public string GuestName { get; set; } = "";
    public string Email { get; set; } = ""; public string Phone { get; set; } = "";
    public string? RoomTypeInterest { get; set; } public string? BudgetRange { get; set; }
    public string Requirements { get; set; } = ""; public string Source { get; set; } = "PublicWebsite";
    public string Status { get; set; } = "New"; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public class Booking {
    public Guid Id { get; set; } = Guid.NewGuid(); public Guid EnquiryId { get; set; }
    public Enquiry? Enquiry { get; set; } public Guid RoomTypeId { get; set; }
    public RoomType? RoomType { get; set; } public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; } public int Quantity { get; set; } = 1;
    public decimal MonthlyRent { get; set; } public string Status { get; set; } = "Pending";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public List<Payment> Payments { get; set; } = [];
}
public class Payment {
    public Guid Id { get; set; } = Guid.NewGuid(); public Guid BookingId { get; set; }
    public Booking? Booking { get; set; } public decimal Amount { get; set; }
    public string Method { get; set; } = "Manual"; public string? Reference { get; set; }
    public string Status { get; set; } = "Pending"; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public class KnowledgeDocument {
    public Guid Id { get; set; } = Guid.NewGuid(); public string Title { get; set; } = "";
    public string Category { get; set; } = ""; public string Content { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
