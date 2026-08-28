using CineGraph.Config;
using CineGraph.Middleware;
using CineGraph.Repositories;
using CineGraph.Repositories.Interfaces;
using CineGraph.Services;
using CineGraph.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Neo4j.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<CognoDbOptions>(builder.Configuration.GetSection("CognoDb"));
builder.Services.Configure<TmdbOptions>(builder.Configuration.GetSection(TmdbOptions.SectionName));

builder.Services.AddSingleton<IDriver>(sp =>
{
    var options = sp.GetRequiredService<IOptions<CognoDbOptions>>().Value;
    return GraphDatabase.Driver(
        options.Uri,
        AuthTokens.Basic(options.Username, options.Password));
});

builder.Services.AddControllers();

builder.Services.AddCors(cors =>
{
    cors.AddPolicy("CineGraphFrontend", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IRecommendationRepository, RecommendationRepository>();
builder.Services.AddScoped<IPathFinderRepository, PathFinderRepository>();
builder.Services.AddHttpClient<IDataSyncService, DataSyncService>();
builder.Services.AddScoped<IDataSyncRepository, DataSyncRepository>();
builder.Services.AddScoped<IDataSyncService, DataSyncService>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IMovieService, MovieService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CineGraph API",
        Version = "v1",
        Description = "Graph-backed movie recommendation API — CognoDB (Neo4j-compatible) via openCypher/Bolt."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CineGraph API v1");
        options.RoutePrefix = "swagger"; // UI served at /swagger
    });
}

// Only force HTTPS redirection outside local dev, to avoid ERR_SSL_PROTOCOL_ERROR
// when the dev cert isn't trusted or you're running plain http locally.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("CineGraphFrontend");

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();