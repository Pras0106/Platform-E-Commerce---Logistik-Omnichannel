using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Application.Services;
using WarehouseErp.Api.Infrastructure.Data;
using WarehouseErp.Api.Infrastructure.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(maxRetryCount: 5)));

builder.Services.AddScoped<IAccountingService, AccountingService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IPosService, PosService>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("OmnichannelCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Omnichannel Warehouse & Logistics ERP API", Version = "v1" });
});

var app = builder.Build();

// Apply EF Core Migrations and seed initial omnichannel data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db);
}

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("OmnichannelCors");
app.MapControllers();
app.MapGet("/", () => Results.Content("""
    <!DOCTYPE html>
    <html lang="id">
    <head>
        <meta charset="utf-8" />
        <title>Omnichannel Warehouse &amp; Logistics ERP API</title>
        <style>
            body { font-family: system-ui, -apple-system, sans-serif; max-width: 760px; margin: 48px auto; padding: 0 20px; color: #0f172a; background: #f8fafc; }
            .card { background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; padding: 24px; box-shadow: 0 1px 3px rgba(0,0,0,.05); }
            h1 { margin-top: 0; font-size: 1.5rem; }
            .badge { display: inline-block; background: #dcfce7; color: #166534; font-size: 12px; font-weight: 700; padding: 4px 10px; border-radius: 9999px; }
            ul { line-height: 1.9; padding-left: 20px; }
            a { color: #4f46e5; text-decoration: none; font-weight: 500; }
            a:hover { text-decoration: underline; }
        </style>
    </head>
    <body>
        <div class="card">
            <span class="badge">RUNNING &bull; .NET 8 WEB API</span>
            <h1>Omnichannel Warehouse, Accounting &amp; Logistics ERP</h1>
            <p>Layanan ERP aktif di port <code>5000</code>. Gunakan tautan berikut untuk mengakses dokumentasi dan endpoint API:</p>
            <ul>
                <li><a href="/swagger">Swagger UI (Dokumentasi &amp; Uji API Interaktif)</a></li>
                <li><a href="/health">Health Check (<code>GET /health</code>)</a></li>
                <li><a href="/api/erp/inventory">Inventaris Gudang (<code>GET /api/erp/inventory</code>)</a></li>
                <li><a href="/api/erp/invoices">Faktur B2B (<code>GET /api/erp/invoices</code>)</a></li>
                <li><a href="/api/erp/accounting/journals">Jurnal Akuntansi (<code>GET /api/erp/accounting/journals</code>)</a></li>
                <li><a href="/api/erp/shipments/assigned?courierId=COURIER-01">Tugas Kurir COURIER-01 (<code>GET /api/erp/shipments/assigned?courierId=COURIER-01</code>)</a></li>
            </ul>
        </div>
    </body>
    </html>
    """, "text/html"));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "warehouse-erp-dotnet", timestamp = DateTimeOffset.UtcNow }));

app.Run();
