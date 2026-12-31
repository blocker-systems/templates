using System.Reflection;
using FluentValidation;
using Jetpack.Middle;
using Jetpack.Middle.Behaviors;
using Jetpack.Middle.Services;
using Jetpack.Results;
using Mediator;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();


builder.Services.AddJetpackResults(); // <-- needed to wire it up.
builder.Services.ConfigureHttpClients();

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidatorPipelineBehavior<,>));

builder.Services.AddAutoMapper(
    typeof(Program).GetTypeInfo().Assembly);

builder.Services.AddValidatorsFromAssemblyContaining<IMiddleSvc>();
builder.Services.AddScoped<IMiddleSvc, MiddleSvc>();

builder.Services.AddJetpackResults();

var app = builder.Build();

app.UseJetpackResults(); // <-- needed to wire it up.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Error.Handling")
            // .AddDocument("v1", "CQRS.IdentityServer", ".well-known/openid-configuration")
            // .WithTheme(ScalarTheme.Mars)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
