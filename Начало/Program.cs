using Microsoft.EntityFrameworkCore;   // обязательно
using Начало.Data;                     // здесь лежит AppDbContext

var builder = WebApplication.CreateBuilder(args);

// подключаем контроллеры и swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// подключаем DbContext и строку подключения (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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
