using MediatR;
using Microsoft.EntityFrameworkCore;
using TemporalStudio.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TemporalStudio")));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TemporalStudio.Application.Commands.WorkflowDefinitions.CreateWorkflowDefinitionCommand).Assembly));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => "Temporal Studio API");

app.Run();
