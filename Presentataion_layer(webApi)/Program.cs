using Database_layer_EFcoreDbFirst_.AppDbContextModels;
using Domain_DAL_BLL_.Features.UserFeature;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AppDbContext registration for userServices DI
builder.Services.AddDbContext<AppDbContext>(opt =>
   {
       opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
   }
);

// UserService registration for UserController DI or add service to the container
builder.Services.AddScoped<UserServices>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
