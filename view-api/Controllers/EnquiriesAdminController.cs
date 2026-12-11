using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarlingHome.Api.Data;
using StarlingHome.Api.Dtos;
using StarlingHome.Api.Models;
using StarlingHome.Api.Services;
using StarlingHome.Api.Services.AI;
namespace StarlingHome.Api.Controllers;
[ApiController,Authorize(Roles="Admin")]
[Route("api/admin/enquiries")]
public class EnquiriesAdminController(AppDbContext db, EnquiryReplyAgent replyAgent):ControllerBase {
    [HttpGet] public async Task<IActionResult> List([FromQuery]string? status) {
        var q=db.Enquiries.AsNoTracking().AsQueryable();
        if(!string.IsNullOrWhiteSpace(status)) q=q.Where(x=>x.Status==status);
        var rows=await q.OrderByDescending(x=>x.CreatedAt).Select(x=>new EnquiryResponse(
            x.Id,x.GuestName,x.Email,x.Phone,x.RoomTypeInterest,x.BudgetRange,x.Requirements,x.Status,x.CreatedAt)).ToListAsync();
        return Ok(rows);
    }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,UpdateEnquiryRequest request) {
        var allowed=new[]{"New","Contacted","Qualified","Converted","Rejected"};
        if(!allowed.Contains(request.Status)) return BadRequest(new {message="Invalid status."});
        var e=await db.Enquiries.FindAsync(id); if(e is null)return NotFound();
        e.Status=request.Status; await db.SaveChangesAsync(); return NoContent();
    }
    [HttpPost("{id:guid}/draft-reply")]
    public async Task<IActionResult> DraftReply(Guid id, CancellationToken ct) {
        var enquiry = await db.Enquiries.FindAsync([id], ct);
        if(enquiry is null) return NotFound();

        try {
            var draft = await replyAgent.GenerateReplyAsync(enquiry, ct);
            return Ok(draft);
        } catch(GeminiApiException ex) {
            return StatusCode(ex.StatusCode is >=500 ? 502 : 503,
                new { message = ex.Message });
        }
    }
}
