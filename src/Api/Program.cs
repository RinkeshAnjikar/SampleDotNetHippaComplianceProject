
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Infrastructure;
using Application.Services;
using Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Intentionally insecure: secrets and keys stored in appsettings.json and read directly
builder.Services.AddSingleton<IPatientRepository, InMemoryPatientRepository>();
builder.Services.AddSingleton<IInsecureKeyStore, InMemoryKeyStore>();
builder.Services.AddScoped<PatientService>();

builder.Services.AddControllers();
var app = builder.Build();

app.MapGet("/", () => "Insecure HIPAA Test API - DO NOT USE IN PRODUCTION");

app.MapPost("/patients", (PatientDto dto, PatientService svc) =>
{
    var p = svc.CreatePatient(dto);
    return Results.Created($"/patients/{p.Id}", p);
});

app.MapGet("/patients", (PatientService svc) => svc.GetAll());

app.MapGet("/keys", (IInsecureKeyStore ks) => ks.GetAllKeys());

app.Run();

public record PatientDto(string FirstName, string LastName, string SSN, string Email);
