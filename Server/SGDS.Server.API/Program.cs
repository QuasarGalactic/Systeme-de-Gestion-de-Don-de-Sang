
using FluentValidation;
using NSwag;
using SGDS.Shared.Common.Responses;

using SGDS.Server.Application;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;

using SGDS.Server.Infrastructure;
using SGDS.Server.Infrastructure.Persistence;
using SGDS.Server.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("SGDSClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApiDocument(options =>
{
    options.Title = "SGDS API";
    options.Version = "v1";

    options.PostProcess = document =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "SGDS API",
            Version = "v1",
            Description = "API ASP.NET Core pour un Système de Gestion de Don de Sang (SGDS)."
        };
    };
});

var app = builder.Build();

app.UseCors("SGDSClient");

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.Path = "/swagger";
    });
    app.UseReDoc(options =>
    {
        options.Path = "/redoc";
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }