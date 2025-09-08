using System.Net.Security;
using System.Reflection.Metadata.Ecma335;
using LearnDOTNet.Controllers;
using Microsoft.AspNetCore.Mvc;
using LearnDOTNet.Services;
using LearnDOTNet.Controllers.Interfaces;
using LearnDOTNet.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<InterfaceCategoyService, CategoryService>();
// Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Where(e => e.Value != null && e.Value.Errors.Count > 0)
                    .SelectMany(e => e.Value?.Errors != null ? e.Value.Errors.Select(x => x.ErrorMessage) : new List<string>()).ToList();
        return new BadRequestObjectResult(ApiResponse<object>.ErrorResponse(errors, 400, "Validation failed"));
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Ading Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

app.MapGet("/", () => "API is running!");

app.MapControllers();
app.Run();



//CRUD
//Create => Create a Category => POST : /api/categories
//Read => Read a Category => GET : /api/categories
//Update => Update a Category => PUT : /api/categories
//Delete => Deelete a Category => Delete : /api/categories

// MVC => Model, View, Controller