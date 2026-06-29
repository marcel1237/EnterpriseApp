using Microsoft.EntityFrameworkCore;
using EnterpriseApp.Application.Interfaces;
using EnterpriseApp.Application.Products.Commands;
using EnterpriseApp.Infrastructure.Messaging;
using EnterpriseApp.Infrastructure.Persistence; // Ajuste conforme o seu namespace
using Microsoft.Extensions.Options;
using EnterpriseApp.Infrastructure.Messaging;

// Vincula a seção "RabbitMQ" do JSON diretamente com a classe C# RabbitMQSettings
builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection("RabbitMQ"));

// Registra o barramento de mensageria lendo as configurações dinamicamente
// builder.Services.AddSingleton<IMessageBus, RabbitMQBus>();


var builder = WebApplication.CreateBuilder(args);

// 1. Recupera a string de conexão do appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// 2. Registra o ApplicationDbContext utilizando o SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// ... restante do código de configuração

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// A. Configuração do Banco de Dados (EF Core) e amarração com a Interface
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));

// Garante que quando a Application pedir IApplicationDbContext, o .NET entregue o contexto do EF
builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ApplicationDbContext>());


// B. Configuração de Mensageria (RabbitMQ)
// Singleton é ideal para mensageria pois reutiliza a mesma conexão física com o broker
builder.Services.AddSingleton<IMessageBus, RabbitMQBus>();


// C. Configuração dos Casos de Uso (Handlers da Camada de Aplicação)
// Registra o Handler responsável por processar a criação de produtos
builder.Services.AddScoped<CreateProductCommandHandler>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); // Mapeia os endpoints dos nossos Controllers

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
