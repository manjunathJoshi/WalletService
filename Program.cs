using WalletService.Common.RestRPC;

using WalletService.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Setup Database
builder.Services.AddDatabaseServices(builder.Configuration);

// 2. Setup Business Logic
builder.Services.AddApplicationServices();

// 1. Register the generic HttpService with a base URL or config
builder.Services.AddHttpClient<IHttpService, ImplHttpService>();

// 2. Register CurrencyService as a standard service (it no longer needs its own special HttpClient)
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
