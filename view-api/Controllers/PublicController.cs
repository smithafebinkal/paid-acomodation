using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;
using StarlingHome.Api.Dtos;
using StarlingHome.Api.Models;
using StarlingHome.Api.Services;
using StarlingHome.Api.Services.AI;
using StarlingHome.Api.Services.Enquiry;
namespace StarlingHome.Api.Controllers;

[ApiController]
[Route("api/accommodations")]
public class AccommodationsController(
    AppDbContext db,
    IAccommodationSearchService searchService) : ControllerBase {
    [HttpGet] public async Task<IActionResult> GetAll() {
        var rows = await db.Accommodations.Where(a=>a.IsPublished).Select(a=>new {
            a.Id,a.Name,a.Slug,a.Description,a.Address,a.Location,a.Phone,a.Email,a.MonthlyFrom,
            RoomTypes=a.RoomTypes.Where(r=>r.IsActive).Select(r=>new {r.Id,r.Name,r.Description,r.MonthlyRent,r.TotalCapacity})
        }).ToListAsync();
        return Ok(rows);
    }
    [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id) {
        var row = await db.Accommodations.Where(a=>a.Id==id && a.IsPublished).Select(a=>new {
            a.Id,a.Name,a.Slug,a.Description,a.Address,a.Location,a.Phone,a.Email,a.MonthlyFrom,
            RoomTypes=a.RoomTypes.Where(r=>r.IsActive).Select(r=>new {r.Id,r.Name,r.Description,r.MonthlyRent,r.TotalCapacity})
        }).FirstOrDefaultAsync();
        return row is null ? NotFound() : Ok(row);
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search(
        AccommodationSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(new { message = "Query is required." });
        }

        try
        {
            var results = await searchService.SearchAsync(
                request.Query,
                new AccommodationSearchFilters(
                    request.Location,
                    request.RoomType,
                    request.MinimumBudget,
                    request.MaximumBudget,
                    request.CheckIn,
                    request.CheckOut,
                    request.ResultCount),
                cancellationToken);
            return Ok(results);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (GeminiApiException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "The embedding service request failed." });
        }
    }
}

[ApiController]
[Route("api/enquiries")]
public class EnquiriesController(AppDbContext db) : ControllerBase {
    [HttpPost] public async Task<ActionResult<EnquiryResponse>> Create(CreateEnquiryRequest request) {
        var e = new Enquiry {
            GuestName=request.GuestName.Trim(), Phone=request.Phone.Trim(),
            Email=request.Email.Trim().ToLowerInvariant(), RoomTypeInterest=request.RoomType?.Trim(),
            BudgetRange=request.BudgetRange?.Trim(), Requirements=request.Requirements?.Trim() ?? "",
            Source=string.IsNullOrWhiteSpace(request.Source) ? "PublicWebsite" : request.Source.Trim(), Status="New"
        };
        db.Enquiries.Add(e); await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Status), new {id=e.Id}, Map(e));
    }
    [HttpGet("{id:guid}/status")] public async Task<IActionResult> Status(Guid id) {
        var x=await db.Enquiries.Where(e=>e.Id==id).Select(e=>new {e.Id,e.Status,e.CreatedAt}).FirstOrDefaultAsync();
        return x is null ? NotFound() : Ok(x);
    }
    internal static EnquiryResponse Map(Enquiry e)=>new(e.Id,e.GuestName,e.Email,e.Phone,e.RoomTypeInterest,e.BudgetRange,e.Requirements,e.Status,e.CreatedAt);
}

[ApiController]
[Route("api/rooms")]
public class AvailabilityController(IRoomAvailabilityService availability) : ControllerBase {
    [HttpGet("{roomTypeId:guid}/availability")]
    public async Task<IActionResult> Get(Guid roomTypeId,[FromQuery]DateOnly checkIn,[FromQuery]DateOnly checkOut,CancellationToken ct) {
        if(checkIn>=checkOut) return BadRequest(new {message="Invalid date range."});
        var room = await availability.GetAsync(roomTypeId, checkIn, checkOut, ct);
        return room is null ? NotFound() : Ok(room);
    }
}
