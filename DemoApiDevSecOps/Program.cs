// Configure Scalar
// 1 Ajouter Scalar.AspNetCore
// 2 Ajouter le 'using Scalar.AspNetCore;'
// 3 Mapper OpenApi avec Scalar
// 4 changer l'url de démarrage dans lauchsettings.json
//   "launchBrowser": true,
//   "launchUrl": "https://localhost:7137/scalar",


using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //3
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
