using System.Text;
using DotNetEnv; // Certifique-se de que este pacote está instalado
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RevendaCarrosApi.Data; // Ajuste conforme o seu namespace

var builder = WebApplication.CreateBuilder(args);

// 1. CARREGAR O .ENV (Isso deve ser a primeira coisa!)
Env.Load();
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");

// Validação de segurança para o desenvolvedor
if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(connectionString))
{
    throw new Exception("ERRO: JWT_KEY ou DATABASE_URL não encontradas no .env. Verifique se o arquivo está na raiz e configurado para 'Copiar se for mais novo'.");
}

// 2. CONFIGURAR O BANCO DE DADOS (Neon)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 3. CONFIGURAR AUTENTICAÇÃO JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER"),
            ValidAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

// 4. CONFIGURAR SWAGGER COM CADEADO
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "Revenda Carros API", Version = "v1" });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Digite: Bearer {seu_token}",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[]{}
        }
    });
});

var app = builder.Build();

// 5. CONFIGURAR MIDDLEWARES
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Revenda Carros API v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

// ORDEM OBRIGATÓRIA: Autenticação antes de Autorização
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();