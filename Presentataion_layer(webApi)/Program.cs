using Database_layer_EFcoreDbFirst_.AppDbContextModels;
using Domain_DAL_BLL_.Features.UserFeature;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Sinks.MSSqlServer;


//Configuration for logging with serilog 
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()                                                                //console
    .WriteTo.File("logs/myFilelogTest-.txt", rollingInterval: RollingInterval.Hour) // file
    .WriteTo.MSSqlServer(
    connectionString: "Server=.\\SQL;Database=CSharpDb;User ID=sa;Password=pyae;TrustServerCertificate=True;",
    sinkOptions: new MSSqlServerSinkOptions
    {
        TableName = "Tbl_LogEvents",
        AutoCreateSqlTable = true
    })                                                                                  //db
    .CreateLogger();
try
{
    Log.Information("Starting web application");

    var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSerilog(); // <-- Add this line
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

}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
