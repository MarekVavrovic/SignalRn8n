using SirnalRn8n.Features.Chat;
using SirnalRn8n.Components;
using SirnalRn8n.Endpoints;
using SirnalRn8n.Hubs;
using SirnalRn8n.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<N8nOptions>(builder.Configuration.GetSection("N8n"));

builder.Services.AddHttpClient<IN8nClient, N8nClient>();
builder.Services.AddSingleton<IHtmlNormalizer, HtmlNormalizer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<UpdateHub>("/updateHub");
app.MapN8nCallbackEndpoints();

app.Run();
