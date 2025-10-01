using ImoveisApi.Data;
using ImoveisApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImoveisApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImoveisController : ControllerBase
{
    private readonly AppDbContext _db;
    public ImoveisController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var imoveis = await _db.Imoveis
            .Include(i => i.Leads)
            .ToListAsync();
        return Ok(imoveis);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var imovel = await _db.Imoveis
            .Include(i => i.Leads)
            .FirstOrDefaultAsync(i => i.Id == id);

        return imovel is null ? NotFound() : Ok(imovel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Imovel imovel)
    {
        _db.Imoveis.Add(imovel);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = imovel.Id }, imovel);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Imovel input)
    {
        var imovel = await _db.Imoveis.FindAsync(id);
        if (imovel is null) return NotFound();

        imovel.Titulo = input.Titulo;
        imovel.Endereco = input.Endereco;
        imovel.Preco = input.Preco;
        imovel.Quartos = input.Quartos;
        imovel.Banheiros = input.Banheiros;
        imovel.Vagas = input.Vagas;
        imovel.AreaPrivativaM2 = input.AreaPrivativaM2;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var imovel = await _db.Imoveis.FindAsync(id);
        if (imovel is null) return NotFound();

        _db.Imoveis.Remove(imovel);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
