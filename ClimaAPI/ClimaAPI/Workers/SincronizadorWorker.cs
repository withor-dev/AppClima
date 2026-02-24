using System.Text.Json;
using ClimaAPI.DTOs.Integration;
using ClimaAPI.Models;
using ClimaAPI.Repositories;

namespace ClimaAPI.Workers;

public class SincronizadorWorker : BackgroundService
{
    private readonly ILogger<SincronizadorWorker> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    // Lista de cidades para monitorar (capitais conforme pedido)
    // Em um sistema real, isso poderia vir do banco de dados
    private readonly List<string> _cidades = new() { "Curitiba", "Sao Paulo", "Rio de Janeiro", "Brasilia" };

    public SincronizadorWorker(
        ILogger<SincronizadorWorker> logger,
        IHttpClientFactory httpClientFactory,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WeatherSyncWorker iniciado.");

        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(15));

        await DoWorkAsync();

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await DoWorkAsync();
        }
    }

    private async Task DoWorkAsync()
    {
        try
        {
            _logger.LogInformation("Iniciando sincronização do clima: {Time}", DateTimeOffset.Now);

            using (var scope = _scopeFactory.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IClimaRepository>();
                var apiKey = _configuration["OpenWeatherMap:ApiKey"];
                var baseUrl = _configuration["OpenWeatherMap:BaseUrl"];

                var client = _httpClientFactory.CreateClient();

                foreach (var cidade in _cidades)
                {
                    try
                    {
                        var url = $"{baseUrl}weather?q={cidade},br&appid={apiKey}&units=metric";

                        var response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            var jsonString = await response.Content.ReadAsStringAsync();
                            var weatherData = JsonSerializer.Deserialize<OpenWeatherResponseDto>(jsonString);

                            if (weatherData != null)
                            {
                                var record = new Clima
                                {
                                    Cidade = weatherData.Name,
                                    Temperatura = weatherData.Main.Temperatura,
                                    TemperaturaMinima = weatherData.Main.TemperaturaMinima,
                                    TemperaturaMaxima = weatherData.Main.TemperaturaMaxima,
                                    Data = DateTime.Now
                                };

                                await repository.AdicionaAsync(record);
                                _logger.LogInformation("Dados salvos para {cidade}", cidade);
                            }
                        }
                        else
                        {
                            _logger.LogError("Falha ao buscar dados para {cidade}. Status: {Code}", cidade,
                                response.StatusCode);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erro ao processar cidade {cidade}", cidade);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro fatal no ciclo do Worker");
        }
    }
}