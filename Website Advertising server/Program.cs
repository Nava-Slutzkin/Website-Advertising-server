using DAL;
using DAL.data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//=====SQL Server Database Context=====
builder.Services.AddDbContext<AdvertisingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//=====DAL Services=====


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();