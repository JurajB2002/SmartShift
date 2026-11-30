using Microsoft.EntityFrameworkCore;
using SmartShift.Data;
using SmartShift.Middleware;
using SmartShift.Services;
using SmartShift.Services.AvailabilityServiceInterface;
using SmartShift.Services.EmployeeServiceInterface;
using SmartShift.Services.PositionServiceInterface;
using SmartShift.Services.ShiftInterface;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<IEmployeeServices, EmployeeService>();
builder.Services.AddScoped<IPositionServiceInterface, PositionServices>();
builder.Services.AddScoped<IAvailabilityInterface, AvailabilityService>();
builder.Services.AddScoped<IShiftInterface, ShiftService>();
builder.Services.AddDbContext<AppDbContext>(option => option.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();
app.Run();





