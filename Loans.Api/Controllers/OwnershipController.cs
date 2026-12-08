using Loans.Domain.Core;
using Microsoft.AspNetCore.Mvc;

namespace Loans.Api.Controllers;

[ApiController]
[Route("api/ownership")]
public sealed class OwnershipController(IOwnershipSource source) : ControllerBase
{
    [HttpGet]
    public OwnershipResponse Get() => OwnershipResponse.FromRows(source.GetRows());
}
