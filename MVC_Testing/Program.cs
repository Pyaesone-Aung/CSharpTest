using Database_EFCore.AppDbContextModels;
using Domain_Services.Features.SaleFeature;
using Domain_Services.Features.UserFeature;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Add authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";

    /*
        ဒီ Code က User မှာ Valid Authentication Cookie မရှိတဲ့အခါ [Authorize] သတ်မှတ်ထားတဲ့ Page ကို ဝင်ဖို့ကြိုးစားရင် Login Page ဆီ Redirect လုပ်ပေးတာပါ။
        
        Cookie မရှိဘူး                           -->Login Page ဆီ Redirect
        Cookie Expire ဖြစ်သွားတယ်               -->Login Page ဆီ Redirect
        Cookie Valid ဖြစ်တယ်	                  -->Authorized Page ကို ဝင်နိုင်တယ်
        Cookie ရှိပေမဲ့ Invalid ဖြစ်တယ်            -->Login Page ဆီ Redirect
        Cookie Valid ဖြစ်ပေမဲ့ Permission မရှိဘူး    -->  login Page ဆီ Redirect

        */
    options.AccessDeniedPath = "/Account/AccessDenied"; // Access denied path
    options.LogoutPath = "/Account/Logout";        // Logout path
    options.ExpireTimeSpan = TimeSpan.FromHours(8); // Cookie expiry time
    options.SlidingExpiration = true;              // Auto-refresh expiry
    options.Cookie.HttpOnly = true;                // Prevent XSS
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
    options.Cookie.SameSite = SameSiteMode.Strict; // CSRF protection
});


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


// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}");
/* server/controller_name/action method/id  
(we can detemine that it is file path or it is mvc route path with this pattern for all attribute like href,Redirect,...)
*/

    app.Run();
