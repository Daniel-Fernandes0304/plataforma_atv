using APIAula01.Data;
using Microsoft.EntityFrameworkCore;
using APIAula01.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers (as classes que recebem as requisições HTTP)
builder.Services.AddControllers();

// Registra o AppDbContext e diz que o banco é SQLite,
// usando a connection string do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Quando alguém pedir ISerieRepository, entregue a implementação com EF
builder.Services.AddScoped<ISerieRepository, SerieRepositoryEf>();
builder.Services.AddScoped<IEpisodioRepository, EpisodioRepositoryEf>();

// Quando alguém pedir ISerieService, entregue um SerieService.
// Scoped: um por requisição, como o AppDbContext que ele usa.
builder.Services.AddScoped<ISerieService, SerieService>();
builder.Services.AddScoped<IEpisodioService, EpisodioService>();

// Swagger: gera a documentação da API e uma página para testar os endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Em desenvolvimento, habilita a página do Swagger em /swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
