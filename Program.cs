using Microsoft.AspNetCore.Mvc;
// requires using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

string mediaFolder = string.Empty;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
mediaFolder = app.Configuration["MediaFolder"].ToString();
#pragma warning restore CS8602 // Dereference of a possibly null reference.

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Ensure the Media directory exists on startup
var mediaPath = Path.Combine(app.Environment.ContentRootPath, mediaFolder);

if (!Directory.Exists(mediaPath))
{
    Directory.CreateDirectory(mediaPath);
}

// Configure Static Files to serve content from the 'Media' folder.
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, mediaFolder)),
    RequestPath = "/" + mediaFolder
});

// Configure default static files (from wwwroot)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();