using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;
using StarlingHome.Api.Dtos;
using StarlingHome.Api.Models;
namespace StarlingHome.Api.Controllers;
[ApiController,Route("api/bookings")]
public class BookingsController(AppDbContext db):ControllerBase {
    [HttpPost] public async Task<IActionResult> Create(CreateBookingRequest request) {
        if(request.CheckIn>=request.CheckOut)return BadRequest(new {message="Check-out must be after check-in."});
        if(request.CheckIn<DateOnly.FromDateTime(DateTime.UtcNow))return BadRequest(new {message="Check-in cannot be in the past."});
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var enquiry=await db.Enquiries.FindAsync(request.EnquiryId);
        if(enquiry is null)return NotFound(new {message="Enquiry not found."});
        var room=await db.RoomTypes.FirstOrDefaultAsync(r=>r.Id==request.RoomTypeId && r.IsActive);
        if(room is null)return NotFound(new {message="Room type not found."});
        var reserved=await db.Bookings.Where(b=>b.RoomTypeId==room.Id &&
            (b.Status=="Pending"||b.Status=="Confirmed"||b.Status=="CheckedIn") &&
            b.CheckIn<request.CheckOut&&b.CheckOut>request.CheckIn).SumAsync(b=>(int?)b.Quantity)??0;
        if(reserved+request.Quantity>room.TotalCapacity)return Conflict(new {message="Not enough availability."});
        var booking=new Booking {EnquiryId=enquiry.Id,RoomTypeId=room.Id,CheckIn=request.CheckIn,
            CheckOut=request.CheckOut,Quantity=request.Quantity,MonthlyRent=room.MonthlyRent,Status="Pending"};
        db.Bookings.Add(booking); await db.SaveChangesAsync(); await tx.CommitAsync();
        return Created($"/api/bookings/{booking.Id}",new {booking.Id,booking.Status,room.Name,booking.CheckIn,booking.CheckOut});
    }
    [HttpGet("{id:guid}")] public async Task<IActionResult> Status(Guid id) {
        var b=await db.Bookings.Where(x=>x.Id==id).Select(x=>new{x.Id,x.Status,x.CheckIn,x.CheckOut,x.CreatedAt}).FirstOrDefaultAsync();
        return b is null?NotFound():Ok(b);
    }
    [Authorize(Roles="Admin"),HttpGet("/api/admin/bookings")]
    public async Task<IActionResult> AdminList() {
        var rows=await db.Bookings.Include(x=>x.Enquiry).Include(x=>x.RoomType).OrderByDescending(x=>x.CreatedAt)
            .Select(x=>new{x.Id,x.Status,x.CheckIn,x.CheckOut,x.Quantity,x.MonthlyRent,GuestName=x.Enquiry!.GuestName,
                GuestEmail=x.Enquiry!.Email,RoomType=x.RoomType!.Name}).ToListAsync();
        return Ok(rows);
    }
    [Authorize(Roles="Admin"),HttpPut("/api/admin/bookings/{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id,ConfirmBookingRequest request) {
        var b=await db.Bookings.Include(x=>x.Payments).FirstOrDefaultAsync(x=>x.Id==id);
        if(b is null)return NotFound();
        if(b.Status is "Cancelled" or "Expired")return Conflict(new {message="Booking cannot be confirmed."});
        b.Payments.Add(new Payment{Amount=request.Amount,Method=request.Method,Reference=request.Reference,Status="Verified"});
        b.Status="Confirmed"; await db.SaveChangesAsync(); return NoContent();
    }
}
