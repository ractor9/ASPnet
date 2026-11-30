
using Microsoft.EntityFrameworkCore;
using RefugiAnimals;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RefugiContext>(o =>
    o.UseSqlite(builder.Configuration
            .GetConnectionString("Refugi"))
        .UseLazyLoadingProxies());
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<AdoptantService>(); 
builder.Services.AddScoped<AnimalService>(); 
builder.Services.AddScoped<VisitaService>();
builder.Services.AddScoped<VoluntariService>(); 
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();