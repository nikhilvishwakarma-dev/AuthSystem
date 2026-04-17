using AuthSystem.Models;
using Microsoft.EntityFrameworkCore; 
using Microsoft.Extensions.Options;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options=>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10); //  yaha time set karo
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// DbContext Configuration
builder.Services.AddDbContext<AuthSystemContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=UserLogin}/{id?}");

app.Run();
