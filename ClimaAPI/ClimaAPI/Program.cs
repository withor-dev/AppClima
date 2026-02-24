using System.Reflection;
using ClimaAPI.Data;
using ClimaAPI.Repositories;
using ClimaAPI.Services;
using ClimaAPI.Workers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ClimaDb"));

builder.Services.AddScoped<IClimaRepository, ClimaRepository>();
builder.Services.AddScoped<IClimaService, ClimaService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("*", policy => { policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); });
});
builder.Services.AddHttpClient();
builder.Services.AddHostedService<SincronizadorWorker>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Clima API",
        Version = "v1",
        Description = "API para monitoramento climático em tempo real",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Withor Lucas Barbosa de Lima",
            Url = new Uri("https://github.com/withor-dev")
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("*");
app.UseAuthorization();

app.MapControllers();

app.Run();