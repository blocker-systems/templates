using System.Reflection;
using BlockerSystems.End;
using BlockerSystems.Results;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddBlockerSystemsResults();
builder.Services.ConfigureHttpClients();

builder.Services.AddAutoMapper(
    typeof(Program).GetTypeInfo().Assembly);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseBlockerSystemsResults();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDeveloperExceptionPage();

app.MapControllers();

app.Run();
