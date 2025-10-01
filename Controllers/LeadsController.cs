using ImoveisApi.Data;
using ImoveisApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImoveisApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadsController : ControllerBase
{
    private readonly AppDbContext _db;
    public LeadsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var leads = await _db.Leads.Include(l => l.Imovel).ToListAsync();
        return Ok(leads);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var lead = await _db.Leads.Include(l => l.Imovel).FirstOrDefaultAsync(l => l.Id == id);
        return lead is null ? NotFound() : Ok(lead);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Lead lead)
    {
        var imovelExists = await _db.Imoveis.AnyAsync(i => i.Id == lead.ImovelId);
        if (!imovelExists) return BadRequest($"ImovelId {lead.ImovelId} não encontrado.");

        _db.Leads.Add(lead);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = lead.Id }, lead);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Lead input)
    {
        var lead = await _db.Leads.FindAsync(id);
        if (lead is null) return NotFound();

        lead.Nome = input.Nome;
        lead.Email = input.Email;
        lead.Telefone = input.Telefone;
        lead.ImovelId = input.ImovelId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var lead = await _db.Leads.FindAsync(id);
        if (lead is null) return NotFound();

        _db.Leads.Remove(lead);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
