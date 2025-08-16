using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using System;
using Users.API.Extensions;
using Users.Application.Extensions;
using Users.Infraestructure.Data;
using Users.Infraestructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowFrontend",
        policy =>
        {
            policy.WithOrigins("*") // 🔁 Cambia al puerto del frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
});

builder.Services.AddApplicationServices();
builder.Services.AddInfraService(builder.Configuration); 


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => { c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Users .API", Version = "v1" }); });

builder.Services.AddSwaggerGen();

var app = builder.Build();



// Esto funciona para Development, Production y Test
app.MigrateDatabase<UserContext>((context, services) =>
{
    var logger = services.GetService<ILogger<UserContextSeed>>();
    UserContextSeed.SeedAsync(context, logger).Wait();
}); 



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");


app.UseAuthorization();

app.MapControllers();

app.Run();


public partial class Program { }// Para que funcione el test de integración, necesitamos que el Program.cs sea parcial