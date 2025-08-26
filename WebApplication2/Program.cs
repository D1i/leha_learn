var builder = WebApplication.CreateBuilder(args);

// Регистрируем контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Включаем middleware Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    // необязательно: сделать Swagger стартовой страницей
    // c.RoutePrefix = string.Empty; // тогда UI будет на "/"
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
