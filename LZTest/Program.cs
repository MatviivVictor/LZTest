using LZTest.Infrastructure;
using LZTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

// Initialize PostgreSQL test container for development
var postgresContainer = new PostgreSqlBuilder()
    .WithImage("postgres:latest")
    .WithDatabase("lztest")
    .WithUsername("postgres")
    .WithPassword("postgres")
    .Build();

await postgresContainer.StartAsync();

var builder = WebApplication.CreateBuilder(args);

// Override connection string if using test container
if (postgresContainer != null)
{
    builder.Configuration["ConnectionStrings:DefaultConnection"] = postgresContainer.GetConnectionString();
}

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration, postgresContainer);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

app.Run();

// Cleanup test container on application shutdown
if (postgresContainer != null)
{
    await postgresContainer.DisposeAsync();
}