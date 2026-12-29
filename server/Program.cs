using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;

// services
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string? connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddSqlite<AppDb>(connectionString);
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

// login cookie
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "gpuse_auth";
        options.Cookie.HttpOnly = true;              // JavaScript cant read it
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;

        
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = 401;
            return context.Response.WriteAsJsonAsync(new { error = "Not logged in" });
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = 403;
            return context.Response.WriteAsJsonAsync(new { error = "Not allowed" });
        };
    });
builder.Services.AddAuthorization();

WebApplication app = builder.Build();

//  middleware

// serve the site from /public
string publicFolder = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "public"));
PhysicalFileProvider site = new PhysicalFileProvider(publicFolder);
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = site });
app.UseStaticFiles(new StaticFileOptions { FileProvider = site });

app.UseAuthentication(); // reads the cookie -> fills context.User
app.UseAuthorization();  // enforces RequireAuthorization()

//  endpoints 
app.MapGet("/api/health", () => new { status = "ok", time = DateTime.UtcNow });
AuthEndpoints.Map(app);
MeEndpoints.Map(app);
// AND BE A SIMPLEEEEEEEEEEEE KINDD OF MANNNNNN, OH IF U DO THIS, IT WILL HELP YOU SOMEEE SUNNY DAYYYYYY
// AND BE A SIMPLEEEEEEEEEEEE KINDD OF MANNNNNN, OH IF U DO THIS, IT WILL HELP YOU SOMEEE SUNNY DAYYYYYY
// AND BE A SIMPLEEEEEEEEEEEE KINDD OF MANNNNNN, OH IF U DO THIS, IT WILL HELP YOU SOMEEE SUNNY DAYYYYYY

// verini endpointsat ktu

app.Run();