using CampusHub.ConfigCenter.Configuration;
using CampusHub.ConfigCenter.Middleware;
using CampusHub.ConfigCenter.Models;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// ===== ПОДКЛЮЧЕНИЕ ИСТОЧНИКОВ КОНФИГУРАЦИИ =====

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
builder.Configuration.AddXmlFile("portal.xml", optional: true, reloadOnChange: true);
builder.Configuration.AddIniFile("notifications.ini", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

var memoryDict = new Dictionary<string, string?>
{
    ["Notifications:Sender"] = "memory-sender@campushub.edu"
};
builder.Configuration.AddInMemoryCollection(memoryDict);
builder.Configuration.AddTextFile("customsettings.txt");

builder.Services.Configure<PortalOptions>(builder.Configuration.GetSection("Portal"));
builder.Services.Configure<NotificationOptions>(builder.Configuration.GetSection("Notifications"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<PortalHeaderMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ===== МАРШРУТЫ =====

app.MapGet("/", () => Results.Text(@"
    <h1>CampusHub.ConfigCenter</h1>
    <p>Учебный сервис диагностики конфигурации</p>
    <ul>
        <li><a href=""/config/raw"">/config/raw</a></li>
        <li><a href=""/config/section/portal"">/config/section/portal</a></li>
        <li><a href=""/config/tree"">/config/tree</a></li>
        <li><a href=""/config/connection"">/config/connection</a></li>
        <li><a href=""/config/providers"">/config/providers</a></li>
        <li><a href=""/config/custom"">/config/custom</a></li>
        <li><a href=""/config/bind"">/config/bind</a></li>
        <li><a href=""/config/options"">/config/options</a></li>
        <li><a href=""/config/effective"">/config/effective</a></li>
    </ul>
", "text/html"));

app.MapGet("/config/raw", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        PortalTitle = config["Portal:Title"],
        SupportEmail = config["Portal:SupportEmail"],
        NotificationsSender = config["Notifications:Sender"]
    });
});

app.MapGet("/config/section/portal", (IConfiguration config) =>
{
    var section = config.GetSection("Portal");
    return Results.Ok(new { Title = section["Title"], AdminName = section["Admin:Name"] });
});

app.MapGet("/config/tree", (IConfiguration config) =>
{
    var result = new Dictionary<string, object?>();
    foreach (var child in config.GetSection("Portal").GetChildren())
    {
        result[child.Key] = child.Value;
    }
    return Results.Ok(result);
});

app.MapGet("/config/connection", (IConfiguration config) =>
{
    var conn = config.GetConnectionString("DefaultConnection");
    return Results.Ok(new { ConnectionString = conn ?? "не найдена" });
});

app.MapGet("/config/providers", (IConfiguration config) =>
{
    var root = (IConfigurationRoot)config;
    var names = new List<string>();
    foreach (var p in root.Providers)
    {
        names.Add(p.GetType().Name);
    }
    return Results.Ok(new { Count = names.Count, Providers = names });
});

app.MapGet("/config/custom", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        CustomKey = config["Portal:CustomKey"],
        AnotherKey = config["Portal:AnotherKey"]
    });
});

app.MapGet("/config/bind", (IConfiguration config) =>
{
    var options = config.GetSection("Portal").Get<PortalOptions>();
    return Results.Ok(options);
});

app.MapGet("/config/options", (IOptions<PortalOptions> portal, IOptions<NotificationOptions> notif) =>
{
    return Results.Ok(new { Portal = portal.Value, Notifications = notif.Value });
});

app.MapGet("/config/effective", (IConfiguration config, IWebHostEnvironment env) =>
{
    return Results.Ok(new
    {
        Environment = env.EnvironmentName,
        PortalTitle = config["Portal:Title"],
        SupportEmail = config["Portal:SupportEmail"],
        NotificationsSender = config["Notifications:Sender"]
    });
});

app.Run();