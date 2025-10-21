using AutoRevisor.Aplicacao.Servicos;
using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Infra.Servicos;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
  c.OperationFilter<AutoRevisor.Api.Swagger.ResponseExamplesOperationFilter>();
});

var origemPadrao = builder.Configuration["Cors:Origem"] ?? "http://localhost:4200";
builder.Services.AddCors(options =>
{
  options.AddDefaultPolicy(policy => policy.WithOrigins(origemPadrao).AllowAnyHeader().AllowAnyMethod());
});

var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=AutoRevisorDb;Trusted_Connection=True;";
builder.Services.AddDbContext<AutoRevisorContext>(opt => opt.UseSqlServer(conn));

builder.Services.AddScoped<RevisorAplicacaoServico>();
builder.Services.AddScoped<IDocumentoServicoOpenXml, DocumentoServicoOpenXml>();
builder.Services.AddScoped<IAuditoriaServico, AuditoriaServico>();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseCors();
app.UseRouting();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
