using Microsoft.EntityFrameworkCore;
using WebApplication1_Microsoft_club.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// IOC - Inversion of Control

builder.Services.AddDbContext<ApplicationDBcontext>(options =>
     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();


var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}
 // middleware 
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
