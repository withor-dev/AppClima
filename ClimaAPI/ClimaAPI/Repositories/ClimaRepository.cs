using ClimaAPI.Data;
using ClimaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClimaAPI.Repositories;

public class ClimaRepository : IClimaRepository
{
    private readonly AppDbContext _context;

    public ClimaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionaAsync(Clima record)
    {
        await _context.Climas.AddAsync(record);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Clima>> BuscarHistoricoAsync(string cidade, DateTime dataInicio, DateTime dataFim)
    {
        return await _context.Climas
            .Where(c => c.Cidade == cidade && c.Data >= dataInicio && c.Data <= dataFim)
            .OrderBy(c => c.Data)
            .ToListAsync();
    }
}