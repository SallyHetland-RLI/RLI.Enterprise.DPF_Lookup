using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using RLI.Enterprise.DPF_Lookup.Data;
using RLI.Enterprise.DPF_Lookup.Interfaces;
using RLI.Observability.RequestAudit.AspNetCore.Builder;
using RLI.Observability.Tracing.AspNetCore.Builder;
using Serilog;

var corsAllowSpecificOrigins = "_cors";
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilogWithConsole((ctx, sp, cfg) =>
{
    cfg
        .Enrich.WithEventMessaging()
        .Enrich.WithTracing();

    cfg.ReadFrom.Configuration(builder.Configuration);
});

if (builder.Environment.IsEnvironment("Local"))
{
    // Load user secrets for this application
    builder.Configuration.AddUserSecrets<Program>(true);
}
else
{
    var path = Path.Combine("config", $"appsettings.{builder.Environment.EnvironmentName}.json");
    builder.Configuration.AddSymlinkedJsonFile(path, false, true);
}

var assemblyFolder = new FileInfo(Assembly.GetEntryAssembly()!.Location).Directory!.FullName;
builder.Configuration.AddKeyPerFile($"{assemblyFolder}/secrets", true, true);


builder.Services.AddControllersWithViews()
.AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.SetupRliDefaults(builder.Services);
    });

builder.Services.AddRazorPages();

builder.Services.AddRequestAudit()
    .ForAspNetCore()
    .ForEventMessaging();

var origin = builder.Configuration.GetValue<string>("CORS:Origin");

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins(origin!);
        });
});

var serviceCollection = builder.Services.AddScoped<IDpfDataAccess, DpfDataAccess>();

var app = builder.Build();

if (app.Environment.IsEnvironment("Local"))
{
    app.UseDeveloperExceptionPage();
    app.UseWebAssemblyDebugging();
    // This normally gets added automatically 
    StaticWebAssetsLoader.UseStaticWebAssets(app.Environment, app.Configuration);
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.UseCors("AllowBlazorApp");
app.MapControllers();
app.UseRequestAudit();

app.MapFallbackToPage("/App");

app.Run();
