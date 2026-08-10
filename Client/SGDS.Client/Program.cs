
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using SGDS.Client;
using SGDS.Client.Features.Demande.Services;
using SGDS.Client.Features.Demande.Services.Interface;


using SGDS.Client.Features.CroixRougeHaitienne.Services;
using SGDS.Client.Features.CroixRougeHaitienne.Services.Interface;

using SGDS.Client.Features.CentrePrelevement.Services;
using SGDS.Client.Features.CentrePrelevement.Services.Interface;

using SGDS.Client.Services.Api.Generated;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Port unique de votre API Back-end
var apiBaseUri = new Uri("https://localhost:5276/");

// HttpClient générique si utilisé ailleurs
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = apiBaseUri });

// Enregistrement du client API généré par NSwag
builder.Services.AddHttpClient<ISGDSApiClient, SGDSApiClient>(client =>
{
    client.BaseAddress = apiBaseUri;
});

builder.Services.AddMudServices();

// Enregistrement de votre service pour les demandes
builder.Services.AddScoped<ICroixRougeHaitienneService, CroixRougeHaitienneService>();
builder.Services.AddScoped<ICentrePrelevementService, CentrePrelevementService>();
//builder.Services.AddScoped<IDemandeService, DemandeService>();

await builder.Build().RunAsync();