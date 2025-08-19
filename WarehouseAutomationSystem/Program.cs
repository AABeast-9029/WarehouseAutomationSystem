using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Interfaces;
using WarehouseAutomationSystem.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IResourcesRepository, ResourcesRepository>();
builder.Services.AddScoped<IUnitsOfMeasureRepository, UnitsOfMeasureRepository>();
builder.Services.AddScoped<IReceiptsRepository, ReceiptsRepository>();

string connection = builder.Configuration.GetConnectionString("DatabaseCon");
builder.Services.AddDbContext<WasDbContext>(options => options.UseNpgsql(connection));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WasDbContext>();

    if (context.Database.EnsureCreated())
    {
        Console.WriteLine("База данных была создана.");
    }
    else
    {
        Console.WriteLine("База данных уже существует.");
    }
}

app.UseDeveloperExceptionPage();
app.UseStatusCodePages();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Receipts}/{action=ReceiptsList}/{id?}");

app.Run();