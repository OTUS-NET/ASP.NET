using System.Net.Http.Headers;
using WeatherApi.Services;

const string ReactCorsPolicy = "ReactClient";

var builder = WebApplication.CreateBuilder(args);
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options => options.AddPolicy(ReactCorsPolicy, policy =>
    policy.WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));
builder.Services.AddControllers();
builder.Services.AddHttpClient<WeatherService>(client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddSpaStaticFiles(options => options.RootPath = "ClientApp/dist");

var app = builder.Build();

app.UseRouting();
app.UseCors(ReactCorsPolicy);
#pragma warning disable ASP0014 // API endpoints must run before the SPA fallback.
app.UseEndpoints(endpoints => endpoints.MapControllers());
#pragma warning restore ASP0014

if (app.Environment.IsDevelopment())
{
    app.UseSpa(spa =>
    {
        spa.Options.SourcePath = "ClientApp";
        spa.UseProxyToSpaDevelopmentServer("http://localhost:5173");
    });
}
else
{
    app.UseSpaStaticFiles();
    app.UseSpa(spa => spa.Options.SourcePath = "ClientApp");
}

app.Run();