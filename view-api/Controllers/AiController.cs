using Microsoft.AspNetCore.Mvc;
using StarlingHome.Api.Dtos;
using StarlingHome.Api.Services.AI;
namespace StarlingHome.Api.Controllers;
[ApiController,Route("api/ai")]
public class AiController(IEnquiryUnderstandingAgent ai):ControllerBase {
    [HttpPost("parse-enquiry")] public async Task<IActionResult> Parse(ParseEnquiryRequest request,CancellationToken ct) {
        if(string.IsNullOrWhiteSpace(request.Message))return BadRequest(new {message="Message is required."});
        return Ok(await ai.UnderstandAsync(request.Message,ct));
    }
}
