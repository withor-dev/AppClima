namespace ClimaAPI.DTOs;

public class ResumoDiarioDto
{
    public string Cidade { get; set; }
    public DateTime Data { get; set; }
    public double Temperatura { get; set; }
    public double TemperaturaMinima { get; set; }
    public double TemperaturaMaxima { get; set; }
    public int Quantidade { get; set; }
}