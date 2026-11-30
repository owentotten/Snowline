using Snowline.Services;

var builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration["urls"]))
{
    builder.WebHost.UseUrls("http://localhost:5198");
}

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ResortStore>();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<NwsForecastService>(client =>
{
    client.BaseAddress = new Uri("https://api.weather.gov/");
    client.Timeout = TimeSpan.FromSeconds(8);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("SnowlineAssignment/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/geo+json");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Resorts}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
