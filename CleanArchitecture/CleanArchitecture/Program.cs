using CleanArchitecture.Application.Services;
using CleanArchitecture.Application.UseCases.Usuario.Create;
using CleanArchitecture.Application.UseCases.Usuario.Get;
using CleanArchitecture.Application.UseCases.Usuario.GetAll;
using CleanArchitecture.Application.UseCases.Usuario.Update;
using Mapster;
using System.Reflection;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Host.UseWolverine(opts =>
{
    // Carrega o assembly CleanArchitecture.Application pelo nome
    var applicationAssembly = Assembly.Load("CleanArchitecture.Application");

    opts.Discovery.IncludeAssembly(applicationAssembly);
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Registro de todas interfaces
builder.Services.AddAllServices("CleanArchitecture");
builder.Services.AddMapster();
// Registro de serviços especificos
builder.Services.ConfigureApplicationApp();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Minha API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
