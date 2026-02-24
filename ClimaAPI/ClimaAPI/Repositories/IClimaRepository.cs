using ClimaAPI.Models;

namespace ClimaAPI.Repositories;

public interface IClimaRepository
{
    Task AdicionaAsync(Clima record);

    Task<IEnumerable<Clima>> BuscarHistoricoAsync(string cidade, DateTime dataInicio, DateTime dataFim);
}