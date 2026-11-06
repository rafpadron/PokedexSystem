using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PokedexApi.Dados;
using PokedexApi.Middleware;
using PokedexApi.Services;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ---- Banco (EF Core + SQLite) ----
builder.Services.AddDbContext<PokedexContext>(o => o.UseSqlite(config.GetConnectionString("Padrao")));

// ---- Injeção de dependência (R4): serviços registrados aqui e recebidos pelo construtor ----
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITreinadorService, TreinadorService>();
builder.Services.AddScoped<IPokemonService, PokemonService>();

// ---- Controllers: JSON malformado / tipos errados viram 400 com { erros: [...] } ----
builder.Services.AddControllers().ConfigureApiBehaviorOptions(o =>
{
    o.InvalidModelStateResponseFactory = _ =>
        new BadRequestObjectResult(new { erros = new[] { "Corpo da requisição inválido ou JSON malformado." } });
});

// ---- CORS (R9): libera o front Angular ----
builder.Services.AddCors(o => o.AddPolicy("Front", p => p
    .WithOrigins("http://localhost:4200")
    .AllowAnyHeader()
    .AllowAnyMethod()));

// ---- JWT (R7) ----
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Emissor"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audiencia"],
            ValidateLifetime = true,                 // token expira
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Chave"]!))
        };
    });
builder.Services.AddAuthorization();

// ---- Swagger (para testar com o botão Authorize) ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole apenas o token (sem a palavra Bearer)."
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---- Banco: aplica as migrations e carrega o seed (os dados persistem entre reinícios) ----
using (var escopo = app.Services.CreateScope())
{
    var ctx = escopo.ServiceProvider.GetRequiredService<PokedexContext>();
    ctx.Database.Migrate();
    DadosIniciais.Popular(ctx);
}

app.UseMiddleware<TratamentoErrosMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Front");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
