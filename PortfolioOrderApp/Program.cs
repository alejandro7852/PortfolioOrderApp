using PortfolioOrderApp.Infrastructure;
using PortfolioOrderApp.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuración de sesiones
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
});

builder.Services.AddSingleton<InstrumentCatalogService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<OrderTicketService>();
builder.Services.AddSingleton<DepositRequestService>();
builder.Services.AddSingleton<ComplianceAuditLogger>();
var app = builder.Build();

app.UseMiddleware<ComplianceTraceMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Shared/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Instruments}/{action=Index}/{id?}");

app.Run();
