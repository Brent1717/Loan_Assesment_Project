using Microsoft.AspNetCore.Mvc;

namespace Loans.Api.Controllers;

[ApiController]
[Route("api/allocations")]
public sealed class AllocationsController(InMemoryAllocationStore store) : ControllerBase
{
    [HttpGet]
    public OwnershipResponse Get() => OwnershipResponse.FromRows(store.GetLatest().Rows);
}
