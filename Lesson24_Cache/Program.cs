var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


////////////////////////
/// Cachelemenin versiyalari:
/// 
/// 1. InMemory     => Ramda saxlanilir.  key - value
/// 2. Output cache => Browser
/// 3. Redis        => DB, key - value
/// 
////////////////////////


builder.Services.AddOutputCache();
builder.Services.AddMemoryCache();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseOutputCache();

app.UseAuthorization();

app.MapControllers();

app.Run();
