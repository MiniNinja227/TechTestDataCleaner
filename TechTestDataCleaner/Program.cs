using TechTestDataCleaner.Services;

// Create Builder
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<ApiService>(); // Creates ApiService when i need it
builder.Services.AddSingleton<CleaningService>(); // Reuse CleaningService

// Build the app
var app = builder.Build();

// Configure the HTTP request pipeline and setting up swagger for testing
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Endpoints here
    // Cleaned records endpoint
app.MapGet("/cleaned-records", async (ApiService api, CleaningService cleaner) =>
{
    var raw = await api.GetRawLearners();

    var cleaned = cleaner.Clean(raw);

    return Results.Ok(cleaned.valid);
});

    // Invalid records endpoint
app.MapGet("/invalid-records", async (ApiService api, CleaningService cleaner) =>
{
    var raw = await api.GetRawLearners();

    var cleaned = cleaner.Clean(raw);

    return Results.Ok(cleaned.invalid);
});

app.Run();
