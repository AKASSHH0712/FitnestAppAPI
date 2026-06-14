using BLL.BLLService;
using BLL.IBLL;
using DAL.DALService;
using DAL.IDAL;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// ✅ Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAuthenticationDAL, AuthenticationDAL>();
builder.Services.AddScoped<IAuthenticationBLL, AuthenticationBLL>();

builder.Services.AddScoped<IEventsBLL,EventsBLL>();
builder.Services.AddScoped<IEventsDAL, EventsDAL>();

builder.Services.AddScoped<IViewProfileBLL, ViewProfileBLL>();
builder.Services.AddScoped<IViewProfileDAL, ViewProfileDAL>();
var app = builder.Build();

// ✅ Enable Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();