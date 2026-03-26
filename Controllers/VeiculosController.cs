using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevendaCarrosApi.Data;
using RevendaCarrosApi.Models;

[Route("api/[controller]")]
[ApiController]
public class VeiculosController : ControllerBase
{
    private readonly AppDbContext _context;

    public VeiculosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Veiculos (Lista todos os carros para o site/IA)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculos()
    {
        return await _context.Veiculos.ToListAsync();
    }

    // POST: api/Veiculos (Cadastra um novo carro)
    [HttpPost]
    public async Task<ActionResult<Veiculo>> PostVeiculo(Veiculo veiculo)
    {
        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetVeiculos), new { id = veiculo.Id }, veiculo);
    }
}