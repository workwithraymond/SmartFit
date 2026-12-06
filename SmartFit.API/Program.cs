using Microsoft.EntityFrameworkCore;
using SmartFit.API.Data;
using SmartFit.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SmartFitDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SmartFitConnection")));

builder.Services.AddControllers();
builder.Services.AddScoped<WorkoutPlanService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("SmartFitFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:8081",
            "http://localhost:8082")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<SmartFitDbContext>();

    await ExerciseSeeder.SeedAsync(context);
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("SmartFitFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
