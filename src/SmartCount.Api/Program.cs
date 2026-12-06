
using SmartCount.Infrastructure.Persistence;

// Builder: Prepare the application and register services.
var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddPersistence(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Build the application.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Run the application.
app.Run();
