using ClimaAPI.DTOs;
using ClimaAPI.Models;
using ClimaAPI.Repositories;

namespace ClimaAPI.Services;

public class ClimaService : IClimaService
{
    private readonly IClimaRepository _repository;

    public ClimaService(IClimaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Clima>> BuscarHistoricoAsync(string cidade, DateTime? dataInicio, DateTime? dataFim)
    {
        var dataInicial = dataInicio ?? DateTime.Today;
        var dataFinal = dataFim ?? dataInicial.AddDays(1).AddTicks(-1);

        return await _repository.BuscarHistoricoAsync(cidade, dataInicial, dataFinal);
    }

    public async Task<ResumoDiarioDto?> BuscarResumoDiarioAsync(string cidade)
    {
        var dataInicio = DateTime.Today;
        var dataFim = dataInicio.AddDays(1).AddTicks(-1);

        var records = await BuscarHistoricoAsync(cidade, dataInicio, dataFim);
        var weatherRecords = records.ToList();

        if (!weatherRecords.Any()) return null;

        return new ResumoDiarioDto
        {
            Cidade = cidade,
            Data = DateTime.Today,
            Temperatura = Math.Round(weatherRecords.Average(w => w.Temperatura), 2),
            TemperaturaMinima = weatherRecords.Min(w => w.TemperaturaMinima),
            TemperaturaMaxima = weatherRecords.Max(w => w.TemperaturaMaxima),
            Quantidade = weatherRecords.Count
        };
    }
}