using BoxingGym.Api.Contracts.Memberships;
using BoxingGym.Api.Infrastructure;
using BoxingGym.Api.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembershipsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MembershipService _membershipService;

    public MembershipsController(AppDbContext db, MembershipService membershipService)
    {
        _db = db;
        _membershipService = membershipService;
    }

    // GET: api/memberships/types
    [HttpGet("types")]
    public async Task<ActionResult<IEnumerable<object>>> GetMembershipTypes()
    {
        var types = await _db.MembershipTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.Price,
                t.MonthlyVisitLimit
            })
            .ToListAsync();

        return Ok(types);
    }

    // POST: api/memberships/issue
    [HttpPost("issue")]
    public async Task<ActionResult<ClientMembershipDto>> IssueMembership(IssueMembershipRequest request, CancellationToken ct)
    {
        var membership = await _membershipService.IssueMembershipAsync(
            request.ClientId,
            request.MembershipTypeId,
            request.Month,
            ct);

        var type = await _db.MembershipTypes.FindAsync(new object[] { membership.MembershipTypeId }, ct);

        var dto = new ClientMembershipDto
        {
            Id = membership.Id,
            ClientId = membership.ClientId,
            MembershipTypeId = membership.MembershipTypeId,
            MembershipTypeName = type!.Name,
            Month = membership.Month,
            StartDate = membership.StartDate,
            EndDate = membership.EndDate,
            InitialVisits = membership.InitialVisits,
            CarriedOverVisits = membership.CarriedOverVisits,
            TotalVisitsAllowed = membership.TotalVisitsAllowed,
            UsedVisits = membership.UsedVisits
        };

        return Ok(dto);
    }

    // GET: api/memberships/client/{clientId}
    [HttpGet("client/{clientId:guid}")]
    public async Task<ActionResult<IEnumerable<ClientMembershipDto>>> GetClientMemberships(Guid clientId)
    {
        var memberships = await _db.ClientMemberships
            .AsNoTracking()
            .Where(cm => cm.ClientId == clientId)
            .OrderByDescending(cm => cm.Month)
            .Select(cm => new ClientMembershipDto
            {
                Id = cm.Id,
                ClientId = cm.ClientId,
                MembershipTypeId = cm.MembershipTypeId,
                MembershipTypeName = cm.MembershipType.Name,
                Month = cm.Month,
                StartDate = cm.StartDate,
                EndDate = cm.EndDate,
                InitialVisits = cm.InitialVisits,
                CarriedOverVisits = cm.CarriedOverVisits,
                TotalVisitsAllowed = cm.TotalVisitsAllowed,
                UsedVisits = cm.UsedVisits
            })
            .ToListAsync();

        return Ok(memberships);
    }
}
