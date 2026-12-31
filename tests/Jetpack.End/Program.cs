using System.Reflection;
using Jetpack.End;
using Jetpack.Results;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddJetpackResults();
builder.Services.ConfigureHttpClients();

builder.Services.AddAutoMapper(
    typeof(Program).GetTypeInfo().Assembly);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseJetpackResults();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDeveloperExceptionPage();

app.MapControllers();

app.Run();
