var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure HTTPS options
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 7273; // Default HTTPS port for development
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI Trading Bot API V1");
        c.RoutePrefix = "swagger"; // Serve UI at /swagger/index.html
    });
}

app.MapControllers();

// Remove the inline minimal API and use controller instead
app.Run();