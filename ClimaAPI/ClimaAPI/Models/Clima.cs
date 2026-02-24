namespace ClimaAPI.Models;

public class Clima
{
    public int Id { get; set; }
    public string Cidade { get; set; }
    public double Temperatura { get; set; }
    public double TemperaturaMinima { get; set; }
    public double TemperaturaMaxima { get; set; }
    public DateTime Data { get; set; }
}