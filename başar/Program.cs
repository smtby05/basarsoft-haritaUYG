using basar.Interfaces;
using Basar.Data;
using basar.Services;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;

var builder = WebApplication.CreateBuilder(args);

// YENÝ EKLENEN KISIM BAÞLANGIÇ --------------------------------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// YENÝ EKLENEN KISIM BÝTÝÞ ----------------------------------


// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), o =>
    {
        o.UseNetTopologySuite();
    }));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPointService, PointService>();
builder.Services.AddScoped<IPolygonService, PolygonService>();
builder.Services.AddScoped<ILineStringService, LineStringService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.UseCors(MyAllowSpecificOrigins);
app.UseDefaultFiles(); // index.html gibi varsayýlan dosyalarý bulmasýný saðlar
app.UseStaticFiles();  // wwwroot klasöründeki dosyalarý sunmasýný saðlar
app.UseAuthorization();

app.MapControllers();

app.Run();