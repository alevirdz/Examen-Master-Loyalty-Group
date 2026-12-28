using LoyaltyStore.Api;
using LoyaltyStore.Api.Documentation;
using LoyaltyStore.Api.ErrorHandling;
using LoyaltyStore.Api.Security;
using LoyaltyStore.Api.Storage;
using LoyaltyStore.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("LoyaltyStore")
    ?? throw new InvalidOperationException("Connection string LoyaltyStore is missing");

builder.Services.AddDataLayer(connectionString);
builder.Services.AddBusinessLayer();
builder.Services.AddSecurity(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();
builder.Services.AddApiDocumentation();

var app = builder.Build();

await app.Services.ApplyMigrationsAsync();
await app.Services.CreateAdministratorIfMissingAsync();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseArticleImages();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
