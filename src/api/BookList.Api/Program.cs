using BookList.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var conn = builder.Configuration.GetConnectionString("Default")
            ?? "server=localhost;port=3306;database=booklist;user=root;password=example";
builder.Services.AddDbContext<BookDbContext>(options =>
    options.UseMySql(conn, ServerVersion.AutoDetect(conn)));

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

// Simple test endpoint
app.MapGet("/", () => "BookList API is running!");

// Ensure database exists for demo/dev; switch to migrations for production
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookDbContext>();
    try { db.Database.ExecuteSqlRaw("DROP TABLE IF EXISTS `ReadingLogs`;"); } catch { }
    try { db.Database.ExecuteSqlRaw("DROP TABLE IF EXISTS `Categories`;"); } catch { }
    db.Database.EnsureCreated();
}

app.Run();
