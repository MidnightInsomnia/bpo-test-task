using BpoTestTask.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureSerilog();

builder.Services.AddApiServices();

builder.Services.AddDatabase();
builder.Services.AddProjectServices();
builder.Services.AddJwtAuth();

var app = builder.Build();

app.UseGlobalExceptionHandler();

app.ApplyDatabaseMigrations();
await app.AddTestManagerAsync();

app.UseDevelopmentSwagger();

app.UseHttpsRedirection();

app.UseAuth();

app.MapControllers();
app.MapHealthChecks();

app.Run();
