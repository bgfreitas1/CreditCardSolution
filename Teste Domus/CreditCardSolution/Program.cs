using CreditCard.Application.Interfaces;
using CreditCard.Application.Services;
using CreditCard.Infrastructure.Configurations;
using CreditCard.Infrastructure.Persistence;
using CreditCard.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.AddSerilogLogging();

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