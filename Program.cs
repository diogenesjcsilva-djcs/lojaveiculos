using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using RevendaCarrosApi.Data;

// Carregamento de variáveis de ambiente (Caminho para o seu .env do Neon)
Env.Load();

// Agora você pode acessar a string de qualquer lugar do sistema
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");

var builder = WebApplication.CreateBuilder(args);

// Configuração do Banco de Dados com Npgsql (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Ativação dos Controllers e do OpenAPI (Swagger/Scalar no VS 2026)
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // O substituto moderno do Swagger no .NET 9/10

var app = builder.Build();

// No VS 2026, o ambiente de desenvolvimento já vem pré-configurado
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Gera o documento da API
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();