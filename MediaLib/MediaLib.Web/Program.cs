using MediaLib.Web.Client.Pages;
using MediaLib.Web.Components;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MediaLib.Web.Client._Imports).Assembly)
    // L'authentification est gérée côté client (JWT vers l'API). Le serveur ne fait que
    // servir la coquille Blazor, il ne doit donc pas exiger de schéma d'authentification
    // pour les pages décorées de [Authorize].
    .WithMetadata(new AllowAnonymousAttribute());

app.Run();
