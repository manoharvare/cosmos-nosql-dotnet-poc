using Microsoft.Azure.Cosmos;

var builder = WebApplication.CreateBuilder(args);

// Cosmos Client Setup
builder.Services.AddSingleton(sp =>
{
    var client = new CosmosClient("https://localhost:8081", "<your-key>");
    var cosmosService = new CosmosDbService(client);
    cosmosService.InitializeAsync().GetAwaiter().GetResult(); // Ensure containers are created
    return cosmosService;
});

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();
