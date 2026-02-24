using ClimaAPI.Models;
using ClimaAPI.Repositories;
using ClimaAPI.Services;
using Moq;

namespace ClimaAPI.Tests;

public class ClimaServiceTests
    {
        [Fact]
        public async Task BuscarHistoricoAsync_ComDadosNoBanco_DeveCalcularEstatisticasCorretamente()
        {
            var mockRepo = new Mock<IClimaRepository>();

            var dadosFalsos = new List<Clima>
            {
                new() { Cidade = "Curitiba", Temperatura = 10, TemperaturaMinima = 10, TemperaturaMaxima = 10, Data = DateTime.Now },
                new() { Cidade = "Curitiba", Temperatura = 20, TemperaturaMinima = 20, TemperaturaMaxima = 20, Data = DateTime.Now },
                new() { Cidade = "Curitiba", Temperatura = 30, TemperaturaMinima = 30, TemperaturaMaxima = 30, Data = DateTime.Now }
            };
            
            mockRepo.Setup(repo => repo.BuscarHistoricoAsync(
                It.IsAny<string>(), 
                It.IsAny<DateTime>(), 
                It.IsAny<DateTime>()))
                .ReturnsAsync(dadosFalsos);

            var service = new ClimaService(mockRepo.Object);
            
            var resultado = await service.BuscarResumoDiarioAsync("Curitiba");
            
            Assert.NotNull(resultado);
            Assert.Equal(20, resultado.Temperatura); 
            Assert.Equal(10, resultado.TemperaturaMinima);
            Assert.Equal(30, resultado.TemperaturaMaxima);
            Assert.Equal(3, resultado.Quantidade);
        }

        [Fact]
        public async Task BuscarResumoDiarioAsync_SemDados_DeveRetornarNull()
        {
            var mockRepo = new Mock<IClimaRepository>();
            
            mockRepo.Setup(repo => repo.BuscarHistoricoAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Clima>());

            var service = new ClimaService(mockRepo.Object);

            var resultado = await service.BuscarResumoDiarioAsync("Curitiba");

            Assert.Null(resultado); 
        }
    }