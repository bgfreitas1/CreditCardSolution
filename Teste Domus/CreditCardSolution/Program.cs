using CreditCardSolution.API.Configurations;
using CreditCardSolution.API.CreditCard.Application.Interfaces;
using CreditCardSolution.API.CreditCard.Application.Services;
using CreditCardSolution.API.CreditCard.Domain.Enums;
using CreditCardSolution.API.CreditCard.Infrastructure.Persistence;
using CreditCardSolution.API.CreditCard.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.AddSerilogLogging();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Desativa o mapeamento automático de erros para ProblemDetails
        options.SuppressMapClientErrors = true;
    });

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("CreditCardDb"));

builder.Services.AddScoped<IProposalRepository, ProposalRepository>();
builder.Services.AddScoped<ProposalService>();
builder.Services.AddScoped<ILogger<ProposalService>, Logger<ProposalService>>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();