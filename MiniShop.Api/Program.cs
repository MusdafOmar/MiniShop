using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MiniShop API",
        Version = "v1"
    });
});

var app = builder.Build();

// Swagger ALWAYS enabled (important)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MiniShop API v1");
    c.RoutePrefix = "swagger"; // http://localhost:PORT/swagger
});

// IMPORTANT: disable HTTPS redirect for now
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
