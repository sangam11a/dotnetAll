using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using cotiviti.Data;
using cotiviti.Controllers;
using cotiviti.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<cotivitiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("cotivitiContext") ?? throw new InvalidOperationException("Connection string 'cotivitiContext' not found.")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapUserEndpoints();

app.Run();
