using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarlingHome.Api.Services.AI;

namespace StarlingHome.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/accommodations")]
public sealed class AccommodationEmbeddingsAdminController(
    IAccommodationEmbeddingService embeddingService) : ControllerBase
{
    [HttpPost("index-embeddings")]
    public async Task<IActionResult> IndexEmbeddings(
        [FromQuery] int? batchSize,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await embeddingService.IndexMissingAsync(
                batchSize,
                cancellationToken);
            return Ok(result);
        }
        catch (ArgumentOutOfRangeException)
        {
            return BadRequest(new { message = "Batch size must be between 1 and 500." });
        }
    }
}
