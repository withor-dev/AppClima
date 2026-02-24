using ClimaAPI.DTOs;
using ClimaAPI.Models;

namespace ClimaAPI.Services;

public interface IClimaService
{
    Task<IEnumerable<Clima>> BuscarHistoricoAsync(string city, DateTime? dataInicio, DateTime? dataFim);

    Task<ResumoDiarioDto?> BuscarResumoDiarioAsync(string city);
}