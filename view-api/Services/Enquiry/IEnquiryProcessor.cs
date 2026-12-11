using StarlingHome.Api.Models;

namespace StarlingHome.Api.Services.Enquiry;

public interface IEnquiryProcessor
{
    Task ProcessAsync(Models.Enquiry enquiry, CancellationToken ct = default);
}
