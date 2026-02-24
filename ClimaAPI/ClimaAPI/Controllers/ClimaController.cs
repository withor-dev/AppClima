using ClimaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClimaAPI.Controllers;

/// <summary>
/// Gerencia as operações de consulta de dados climatológicos históricos e estatísticos.
/// </summary>
[ApiController]
[Route("api/clima")]
public class ClimaController : ControllerBase
{
    private readonly IClimaService _weatherService;
    private readonly ILogger<ClimaController> _logger;

    public ClimaController(IClimaService weatherService, ILogger<ClimaController> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    /// <summary>
    /// Recupera o histórico de temperaturas de uma cidade específica.
    /// </summary>
    /// <remarks>
    /// Retorna uma lista de registros contendo temperatura, mínima, máxima e data/hora da captura.
    /// </remarks>
    /// <param name="cidade">O nome da cidade (ex: Curitiba, Sao Paulo).</param>
    /// <param name="dataInicio">Data inicial opcional (formato YYYY-MM-DD).</param>
    /// <param name="dataFim">Data final opcional (formato YYYY-MM-DD).</param>
    /// <returns>Uma lista de registros climáticos.</returns>
    [HttpGet("historico/{cidade}")]
    public async Task<IActionResult> BuscarHistorico(string cidade, [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(cidade))
                return BadRequest("O nome da cidade é obrigatório.");

            var data = await _weatherService.BuscarHistoricoAsync(cidade, dataInicio, dataFim);

            return Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar histórico.");
            return StatusCode(500, "Erro interno ao processar a requisição.");
        }
    }

    /// <summary>
    /// Obtém o resumo estatístico do dia atual.
    /// </summary>
    /// <remarks>
    /// Calcula e retorna os dados consolidados do dia corrente.
    /// </remarks>
    /// <param name="cidade">O nome da cidade para filtrar.</param>
    /// <returns>Objeto contendo a média, mínima, máxima e contagem de registros.</returns>
    [HttpGet("resumo/{cidade}")]
    public async Task<IActionResult> BuscarResumoDiario(string cidade)
    {
        if (string.IsNullOrWhiteSpace(cidade))
            return BadRequest("O nome da cidade é obrigatório.");

        var summary = await _weatherService.BuscarResumoDiarioAsync(cidade);

        if (summary == null)
        {
            return NotFound(new { message = $"Nenhum dado encontrado para {cidade} hoje." });
        }

        return Ok(summary);
    }
}