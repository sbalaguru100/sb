var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Data access
builder.Services.AddScoped<Ads.Planning.Api.Data.EquipmentRepository>();
builder.Services.AddScoped<Ads.Planning.Api.Data.EquipmentSetRepository>();
builder.Services.AddScoped<Ads.Planning.Api.Data.ResourceSchedulingRepository>();

// CORS for the Vite dev server (React SPA).
const string SpaCorsPolicy = "SpaCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(SpaCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(SpaCorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
