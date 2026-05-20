using Microsoft.EntityFrameworkCore;
using SSRM.MedicalCoding.Application.Interfaces;
using SSRM.MedicalCoding.Application.Services;
using SSRM.MedicalCoding.Infrastructure.Data;
using SSRM.MedicalCoding.Infrastructure.Repositories;
using SSRM.MedicalCoding.Application.Interfaces;
using SSRM.MedicalCoding.Application.Services;
using SSRM.MedicalCoding.Infrastructure.Data;
using SSRM.MedicalCoding.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlCon")));
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

}
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
