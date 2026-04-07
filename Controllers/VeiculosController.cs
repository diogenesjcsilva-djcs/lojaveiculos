using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevendaCarrosApi.Data;
using RevendaCarrosApi.Models;

[Authorize] // <--- Ninguém entra sem Token agora!
[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly AppDbContext _context;

    public VeiculosController(AppDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous] // Mas qualquer um pode VER os carros (GET)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculos()
    {
        var veiculos = await _context.Veiculos.ToListAsync();
        return Ok(veiculos);
    }

    // O POST continua protegido pelo [Authorize] lá de cima
    [HttpPost]
    public async Task<ActionResult<Veiculo>> PostVeiculo(Veiculo veiculo)
    {
        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync();

        // Retorna 201 Created com o objeto criado
        return CreatedAtAction(nameof(GetVeiculo), new { id = veiculo.Id }, veiculo);
    }
    // 1. BUSCAR POR ID (Read Single)
    // GET: api/veiculos/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Veiculo>> GetVeiculo(Guid id)
    {
        var veiculo = await _context.Veiculos.FindAsync(id);

        if (veiculo == null) return NotFound("Veículo não encontrado.");

        return veiculo;
    }

    // 2. ATUALIZAR (Update)
    // PUT: api/veiculos/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutVeiculo(Guid id, Veiculo veiculo)
    {
        if (id != veiculo.Id) return BadRequest("O ID do corpo não coincide com o ID da URL.");

        _context.Entry(veiculo).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Veiculos.Any(e => e.Id == id)) return NotFound();
            else throw;
        }

        return NoContent(); // Retorno padrão para sucesso em Update (204)
    }

    // 3. DELETAR (Delete)
    // DELETE: api/veiculos/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVeiculo(Guid id)
    {
        var veiculo = await _context.Veiculos.FindAsync(id);
        if (veiculo == null) return NotFound();

        _context.Veiculos.Remove(veiculo);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Veículo {veiculo.Modelo} removido com sucesso!" });
    }

    // GET: api/veiculos/busca?anoMin=2015&anoMax=2020
    [HttpGet("busca")]
    public async Task<ActionResult<IEnumerable<Veiculo>>> SearchVeiculos(
        [FromQuery] string? marca,
        [FromQuery] decimal? precoMin,
        [FromQuery] decimal? precoMax,
        [FromQuery] int? anoMin,     // Novo: Ano inicial
        [FromQuery] int? anoMax,     // Novo: Ano final
        [FromQuery] string? tag)
    {
        // Iniciando a consulta no seu _context
        var query = _context.Veiculos.AsQueryable();

        // Filtro de Marca
        if (!string.IsNullOrEmpty(marca))
        {
            query = query.Where(v => v.Marca.ToLower().Contains(marca.ToLower()));
        }

        // Filtro de Preço (Intervalo)
        if (precoMin.HasValue) query = query.Where(v => v.Preco >= precoMin.Value);
        if (precoMax.HasValue) query = query.Where(v => v.Preco <= precoMax.Value);

        // --- NOVO: FILTRO DE ANO (INTERVALO) ---
        if (anoMin.HasValue)
        {
            query = query.Where(v => v.Ano >= anoMin.Value);
        }

        if (anoMax.HasValue)
        {
            query = query.Where(v => v.Ano <= anoMax.Value);
        }
        // ---------------------------------------

        // Filtro de Tags
        if (!string.IsNullOrEmpty(tag))
        {
            query = query.Where(v => v.Tags.Contains(tag));
        }

        var resultados = await query.ToListAsync();

        if (resultados.Count == 0)
            return NotFound("Nenhum veículo encontrado com esses critérios.");

        return Ok(resultados);
    }
}

