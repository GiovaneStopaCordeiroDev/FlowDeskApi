using FlowDesk_API_.Context;
using FlowDesk_API_.Exceptions;
using FlowDesk_API_.Interfaces;
using FlowDesk_API_.Modelos;
using FlowDesk_API_.RabbitMQ;
using FlowDesk_API_.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OllamaSharp;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes =
            new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                }
            };

        foreach (var path in document.Paths.Values)
        {
            foreach (var operation in path.Operations.Values)
            {
                operation.Security ??= [];

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer", document)] = []
                    });
            }
        }

        return Task.CompletedTask;
    });
});

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Configure a chave Jwt:Secret.");
var OllamaUrl = builder.Configuration["Ollama:Url"]
    ?? throw new InvalidOperationException("Configure a URL do Ollama.");
var OllamaModel = builder.Configuration["Ollama:Model"]
    ?? throw new InvalidOperationException("Configure o modelo do Ollama.");

builder.Services.AddSingleton<IChatClient>(new OllamaApiClient(OllamaUrl, OllamaModel));
builder.Services.AddScoped<IProducerChamados, RabbitProducer>();
builder.Services.AddScoped<ChamadoService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<EmpresaService>();
builder.Services.AddScoped<IClassificadorPrioridade, ClassificadorOllamaService>();
builder.Services.AddExceptionHandler<ExceptionHandler>();

builder.Services
    .AddIdentity<Usuario, IdentityRole>()
    .AddEntityFrameworkStores<FlowDeskContext>()
    .AddDefaultTokenProviders();


builder.Services.AddAuthentication(opts =>
{
    opts.DefaultAuthenticateScheme =
    JwtBearerDefaults.AuthenticationScheme;
    opts.DefaultChallengeScheme =
    JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(opts =>
{
    opts.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"])),
        ValidateAudience = false,
        ValidateIssuer = false,
        ClockSkew = TimeSpan.Zero

    };
});


var connectionString = builder.Configuration["ConnectionStrings:FlowDeskConnection"]
    ?? throw new InvalidOperationException("Configure a connection string FlowDeskConnection.");
builder.Services.AddDbContext<FlowDeskContext>(opts => opts.UseNpgsql(connectionString));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] perfis =
    {
        "Administrador",
        "Gestor",
        "Tecnico",
        "Cliente"
    };

    foreach (var perfil in perfis)
    {
        if (!await roleManager.RoleExistsAsync(perfil))
        {
            var resultado = await roleManager.CreateAsync(
                new IdentityRole(perfil));

            if (!resultado.Succeeded)
            {
                throw new Exception(
                    $"Erro ao criar o perfil {perfil}");
            }
        }
    }
}

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "FlowDesk API v1");
    });
}

app.UseAuthentication();

app.UseExceptionHandler("/error");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }