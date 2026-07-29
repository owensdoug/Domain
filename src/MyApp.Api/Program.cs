using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Infrastructure;
using MyApp.Infrastructure.Persistence;
using MyApp.Infrastructure.Messaging;
using MyApp.Domain.Sample;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddMyAppInfrastructure(configuration, migrationsAssembly: typeof(ApplicationDbContext).Assembly.FullName,
    typeof(MyApp.Domain.Sample.Order), typeof(MediatRDomainEventDispatcher));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "MyApp API is running.");
app.MapControllers();

app.Run();
