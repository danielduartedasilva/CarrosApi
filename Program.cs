using CarrosApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=carros.db"));
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
