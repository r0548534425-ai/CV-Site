using Portfolio.Services; // לוודא שמופיע
using Scrutor; // לוודא שמופיע

var builder = WebApplication.CreateBuilder(args);

// 1. הזרקת ההגדרות (מתוך secrets.json)
builder.Services.Configure<GitHubSettings>(builder.Configuration.GetSection("GitHub"));

// 2. הוספת Memory Cache
builder.Services.AddMemoryCache();

// 3. הוספת השירותים (עם ה-Decorator)
// קודם רושמים את השירות הרגיל
builder.Services.AddScoped<IGitHubService, GitHubService>();

// אחר כך אומרים ל-Scrutor: "תעטוף את השירות הזה ב-CachedGitHubService"
builder.Services.Decorate<IGitHubService, CachedGitHubService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// שאר הקוד הרגיל...
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
