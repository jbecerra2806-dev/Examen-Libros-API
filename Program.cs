using BackendLibrosApi.Data;
using BackendLibrosApi.Interfaces;
using BackendLibrosApi.Mappings;
using BackendLibrosApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Configurar PostgreSQL (Entity Framework Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Configurar AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 3. Inyección de Dependencias (IoC) y Patrones repositorio
builder.Services.AddScoped(typeof(BackendLibrosApi.Repositories.IRepository<>), typeof(BackendLibrosApi.Repositories.Repository<>));
builder.Services.AddScoped<BackendLibrosApi.Repositories.IUnitOfWork, BackendLibrosApi.Repositories.UnitOfWork>();
builder.Services.AddScoped<ILibroService, LibroService>();

// 4. Configurar CORS (Para que el Frontend React pueda comunicarse con la API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Puertos comunes de Vite y ReactApp
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// 5. Soporte para AWS Lambda Serverless 
// builder.Services.AddAWSLambdaHosting(Amazon.Lambda.AspNetCoreServer.Hosting.LambdaEventSource.HttpApi);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
