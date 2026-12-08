using System.Globalization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TontikMonopoly.Core.Data;
using TontikMonopoly.Web;
using TontikMonopoly.Web.Services;

CultureInfo.DefaultThreadCurrentCulture = GameData.TrCulture;
CultureInfo.DefaultThreadCurrentUICulture = GameData.TrCulture;
CultureInfo.CurrentCulture = GameData.TrCulture;
CultureInfo.CurrentUICulture = GameData.TrCulture;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<GameSession>();
builder.Services.AddSingleton<PhotoStore>();
builder.Services.AddSingleton<HistoryStore>();
builder.Services.AddSingleton<BackupTracker>();
builder.Services.AddSingleton<ArchiveExporter>();

await builder.Build().RunAsync();
