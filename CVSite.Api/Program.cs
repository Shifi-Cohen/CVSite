using CVSite.Service;
using Microsoft.AspNetCore.Diagnostics;
using Octokit;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// מחבר את החלק "GitHub" שבהגדרות (User Secrets) למחלקה GitHubOptions
builder.Services.Configure<GitHubOptions>(builder.Configuration.GetSection("GitHub"));
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.AddScoped<IGitHubActivityService, GitHubService>();
// Scrutor: כל מי שמבקש IGitHubService יקבל את CachedGitHubService שעוטף את GitHubService
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

var app = builder.Build();

// טיפול מרכזי בשגיאות: כל Exception הופך לתשובה עם קוד HTTP מתאים והודעה ברורה
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

    var (status, message) = error switch
    {
        ArgumentException e => (400, e.Message),
        AuthorizationException => (401, "הטוקן של GitHub לא תקין"),
        RateLimitExceededException => (429, "נגמרה מכסת הבקשות ל-GitHub, נסי שוב מאוחר יותר"),
        ApiException e => ((int)e.StatusCode, e.Message),
        _ => (500, "אירעה שגיאה בשרת")
    };

    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(new { error = message });
}));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
