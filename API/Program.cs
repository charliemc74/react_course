using API.Middleware;
using Application.Activities.Queries;
using Application.Activities.Validators;
using Application.Core;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("ActivitiesConnection"));
});
builder.Services.AddCors();

// Finds every IRequestHandler in the Application project and registers it.
// AddOpenBehavior runs ValidationBehavior around every handler.
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<GetActivityListQueryHandler>();
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Finds every FluentValidation validator in the Application project.
builder.Services.AddValidatorsFromAssemblyContaining<CreateActivityCommandValidator>();
builder.Services.AddTransient<ExceptionMiddleware>();

// Finds every AutoMapper Profile in the Application project.
// The licence key is read from the AUTOMAPPER_LICENSE_KEY environment variable, so it never goes in Git.
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfiles).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.

// Let the React dev server (vite.config.ts port) call this API. Must come before MapControllers.
app.UseCors(policy => policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithOrigins("http://localhost:3001", "https://localhost:3001"));

// After UseCors, so error responses still carry the CORS headers React needs to read them.
app.UseMiddleware<ExceptionMiddleware>();

//app.UseAuthorization();

app.MapControllers();

// Apply any pending migrations and seed the database when the app starts.
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    await DbInitializer.SeedData(context);
}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration.");
}

app.Run();
