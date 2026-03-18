using Microsoft.EntityFrameworkCore;
using _20251900173_AngelCastillo_Examen2POO.Data;
using _20251900173_AngelCastillo_Examen2POO.Interfaces;
using _20251900173_AngelCastillo_Examen2POO.Repositories;
using _20251900173_AngelCastillo_Examen2POO.Services.AppServices;
using _20251900173_AngelCastillo_Examen2POO.Services.DomainServices;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClinicaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<PacienteDomainService>();
builder.Services.AddScoped<PacienteService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapControllers();

app.Run();