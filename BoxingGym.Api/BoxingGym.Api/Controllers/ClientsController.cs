using BoxingGym.Api.Contracts.Clients;
using BoxingGym.Api.Domain;
using BoxingGym.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClientsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/clients
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
    {
        var clients = await _db.Clients
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => new ClientDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                Email = c.Email,
                BirthDate = c.BirthDate,
                Source = c.Source,
                Status = (int)c.Status,
                Notes = c.Notes
            })
            .ToListAsync();

        return Ok(clients);
    }

    // GET: api/clients/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDto>> GetClient(Guid id)
    {
        var client = await _db.Clients
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClientDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                Email = c.Email,
                BirthDate = c.BirthDate,
                Source = c.Source,
                Status = (int)c.Status,
                Notes = c.Notes
            })
            .FirstOrDefaultAsync();

        if (client == null)
            return NotFound();

        return Ok(client);
    }

    // POST: api/clients
    [HttpPost]
    public async Task<ActionResult<ClientDto>> CreateClient(CreateClientRequest request)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            BirthDate = request.BirthDate,
            Source = request.Source,
            Status = (ClientStatus)request.Status,
            Notes = request.Notes
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var dto = new ClientDto
        {
            Id = client.Id,
            FullName = client.FullName,
            Phone = client.Phone,
            Email = client.Email,
            BirthDate = client.BirthDate,
            Source = client.Source,
            Status = (int)client.Status,
            Notes = client.Notes
        };

        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, dto);
    }

    // PUT: api/clients/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateClient(Guid id, UpdateClientRequest request)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null)
            return NotFound();

        client.FullName = request.FullName;
        client.Phone = request.Phone;
        client.Email = request.Email;
        client.BirthDate = request.BirthDate;
        client.Source = request.Source;
        client.Status = (ClientStatus)request.Status;
        client.Notes = request.Notes;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/clients/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteClient(Guid id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null)
            return NotFound();

        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
