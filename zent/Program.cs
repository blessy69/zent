using System; // Required for TimeSpan

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 🎯 START OF SESSION CONFIGURATION: Add the Session service 🎯
builder.Services.AddDistributedMemoryCache(); // 1. Required service for storing session data
builder.Services.AddSession(options =>
{
    // Set a timeout for the session (optional, but recommended)
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true; // Makes the session cookie inaccessible to client-side script
    options.Cookie.IsEssential = true; // Ensures the session cookie is saved
});
// 🎯 END OF SESSION CONFIGURATION 🎯


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🎯 START OF SESSION CONFIGURATION: Add the Session middleware 🎯
// This MUST be called after UseRouting() and before UseAuthorization()
app.UseSession();
// 🎯 END OF SESSION CONFIGURATION 🎯

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login_Pageload}/{id?}");

app.Run();