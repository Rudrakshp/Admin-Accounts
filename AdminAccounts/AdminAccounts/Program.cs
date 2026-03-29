using AdminAccounts.Data;
using AdminAccounts.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------
// 1. Services
// ---------------------------------------------------
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(opts =>
{
    opts.IdleTimeout = TimeSpan.FromMinutes(30);
    opts.Cookie.HttpOnly = true;
    opts.Cookie.IsEssential = true;
});
builder.Services.AddScoped<AdminAccounts.Services.IPaymentService, AdminAccounts.Services.PaymentService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddHttpContextAccessor();

// ---------------------------------------------------
// 2. Build the app
// ---------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------
// 3. **DETAILED ERRORS** – show full stack trace in browser
// ---------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Development – yellow-screen-of-death
    app.UseDeveloperExceptionPage();
}
else
{
    // Production (or IIS) – still show *detailed* errors for debugging
    // **REMOVE** the line below once the problem is solved
    app.UseDeveloperExceptionPage();

    // OPTIONAL: fallback to a friendly page when you go live
    // app.UseExceptionHandler("/Home/Error");
}

// ---------------------------------------------------
// 4. Standard pipeline
// ---------------------------------------------------
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();          // <-- must be **after** UseRouting, **before** UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

// ---------------------------------------------------
// 5. **HEALTH-CHECK** (optional but handy)
// ---------------------------------------------------
//app.MapHealthChecks("/health");

// ---------------------------------------------------
// 6. Run
// ---------------------------------------------------
app.Run();