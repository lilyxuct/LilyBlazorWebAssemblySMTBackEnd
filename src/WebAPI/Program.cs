using Application;
using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Infrastructure.DbContexts;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

var keyVaultName = builder.Configuration["KeyVaultName"];
var hasConfiguredKeyVault = !string.IsNullOrWhiteSpace(keyVaultName)
    && !string.Equals(keyVaultName, "your-keyvault-name", StringComparison.OrdinalIgnoreCase);
var hasDefaultConnectionString = !string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection"));

if (!hasDefaultConnectionString && hasConfiguredKeyVault && !builder.Environment.IsEnvironment("Testing"))
{
    builder.Configuration.AddAzureKeyVault(
        new Uri($"https://{keyVaultName}.vault.azure.net/"),
        new DefaultAzureCredential());
}

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var seedSampleDataOnStartup = builder.Configuration.GetValue<bool>("SeedSampleDataOnStartup");
if (seedSampleDataOnStartup)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<StudentManagementDBContext>();
    await StudentManagementDbInitializer.SeedAsync(dbContext);
}

// Enable CORS for the client app running inside a Docker container
//app.UseCors(options => options.WithOrigins("http://localhost:8080").AllowAnyHeader().AllowAnyMethod());

//// Enable CORS for the client app running on localhost
//app.UseCors(options => options.WithOrigins("https://localhost:7147").AllowAnyHeader().AllowAnyMethod());

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientCors", policy =>
    {
        policy.WithOrigins(
                "https://stlilystudentwasm01.z13.web.core.windows.net",
                "https://localhost:7147",
                "http://localhost:5089")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

app.UseCors("ClientCors");

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }