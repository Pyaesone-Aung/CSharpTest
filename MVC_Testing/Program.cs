using Database_EFCore.AppDbContextModels;
using Domain_Services.Features.SaleFeature;
using Domain_Services.Features.UserFeature;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// AppDbContext registration for userServices DI
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
}
);

// UserService registration for UserController DI or add service to the container
builder.Services.AddScoped<UserServices>();
builder.Services.AddScoped<SaleService>();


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

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
/* server/controller_name/action method/id  
   (we can detemine that it is file path or it is mvc route path with this pattern for all attribute like href,Redirect,...)
*/

app.Run();
