using Azure.Identity;
using BLL.Services;
using DAL.Context;
using DAL.Repositories.Implementation;
using DAL.Repositories.Interfaces;
using DotNetEnv;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.EntityFrameworkCore;

//Env.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureKeyVault(
    new Uri("https://web-api-key-vault.vault.azure.net/"),
    new DefaultAzureCredential());


// Add Application Insights telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<TeacherService>();

var connectionString = builder.Configuration["db-connection"];

//builder.Logging.AddApplicationInsights(configureTelemetryConfiguration: (config) => config.ConnectionString = "InstrumentationKey=InstrumentationKey=dac9fdeb-cd9e-4f4a-8085-1571543f3d48;IngestionEndpoint=https://germanywestcentral-1.in.applicationinsights.azure.com/;LiveEndpoint=https://germanywestcentral.livediagnostics.monitor.azure.com/;ApplicationId=a021eaeb-9c3e-4a3c-bf2b-b59d5787cc26", configureApplicationInsightsLoggerOptions: (options) => { });
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration["db-connection"],
    b => b.MigrationsAssembly("AppInsign")));

var app = builder.Build();

//var logger = app.Services.GetRequiredService<ILogger<Program>>(); logger.LogCritical("MyError"+connectionString);

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
