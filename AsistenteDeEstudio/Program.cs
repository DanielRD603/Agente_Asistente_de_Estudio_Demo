using Microsoft.Extensions.AI;
using StudyAssistantDemo.Configuration;
using StudyAssistantDemo.Techniques;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
});

builder.Services.Configure<OllamaSettings>(builder.Configuration.GetSection("Ollama"));
builder.Services.Configure<AssistantSettings>(builder.Configuration.GetSection("Assistant"));

var ollamaSettings = builder.Configuration.GetSection("Ollama").Get<OllamaSettings>() ?? new OllamaSettings();

builder.Services.AddSingleton<IChatClient>(_ => new OllamaChatClient(
    new Uri(ollamaSettings.BaseUrl),
    ollamaSettings.Model));

builder.Services.AddScoped<IPromptingTechnique, ZeroShot>();
builder.Services.AddScoped<IPromptingTechnique, FewShot>();
builder.Services.AddScoped<IPromptingTechnique, ChainOfThought>();
builder.Services.AddScoped<IPromptingTechnique, RolePrompting>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();