using System.ComponentModel.DataAnnotations;
namespace StarlingHome.Api.Dtos;
public record CreateEnquiryRequest(
    [Required, StringLength(140)] string GuestName,
    [Required, Phone, StringLength(30)] string Phone,
    [Required, EmailAddress, StringLength(200)] string Email,
    [StringLength(100)] string? RoomType,
    [StringLength(100)] string? BudgetRange,
    [StringLength(3000)] string? Requirements,
    [StringLength(40)] string? Source);
public record EnquiryResponse(Guid Id, string GuestName, string Email, string Phone,
    string? RoomTypeInterest, string? BudgetRange, string Requirements, string Status, DateTimeOffset CreatedAt);
public record UpdateEnquiryRequest(string Status);
public record CreateBookingRequest([Required] Guid EnquiryId, [Required] Guid RoomTypeId,
    DateOnly CheckIn, DateOnly CheckOut, [Range(1,10)] int Quantity = 1);
public record ConfirmBookingRequest([Range(0.01,10000000)] decimal Amount, string Method, string? Reference);
public record AdminLoginRequest([Required] string Username, [Required] string Password);
public record AdminLoginResponse(string AccessToken, DateTimeOffset ExpiresAt);
public record ParseEnquiryRequest(string Message);
public record AccommodationSearchRequest(
    string Query,
    string? Location,
    string? RoomType,
    decimal? MinimumBudget,
    decimal? MaximumBudget,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int? ResultCount);
