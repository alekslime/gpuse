using System.Net.Mail;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class AuthEndpoints
{
    public static void Map(WebApplication app)
    {
        RouteGroupBuilder auth = app.MapGroup("/api/auth");
        auth.MapPost("/signup", Signup);
        auth.MapPost("/login", Login);
        auth.MapPost("/logout", Logout);
    }

    // POST /api/auth/signup
    public static async Task<IResult> Signup(SignupRequest req, AppDb db, IPasswordHasher<User> hasher, HttpContext context)
    {
        string email = NormalizeEmail(req.Email);
        string handle = NormalizeHandle(req.Handle);
        string password = req.Password ?? "";

        string? error = ValidateEmail(email) ?? ValidateHandle(handle) ?? ValidatePassword(password);
        if (error != null)
        {
            return Results.BadRequest(new { error = error });
        }

        if (await db.Users.AnyAsync(u => u.Email == email))
        {
            return Results.Conflict(new { error = "Email is already taken" });
        }
        if (await db.Users.AnyAsync(u => u.Handle == handle))
        {
            return Results.Conflict(new { error = "Handle is already taken" }); //409-> conflict
        }

        User user = new User();
        user.Email = email;
        user.Handle = handle;
        user.PasswordHash = hasher.HashPassword(user, password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        await SignIn(context, user); // log them in straight away
        return Results.Ok(UserDto.From(user));
    }

    // POST /api/auth/login
    public static async Task<IResult> Login(LoginRequest req, AppDb db, IPasswordHasher<User> hasher, HttpContext context)
    {
        string email = NormalizeEmail(req.Email);
        string password = req.Password ?? "";

        User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            
            return Results.Json(new { error = "Invalid email or password, kush je ti IDENTIFIKOHU" }, statusCode: 401);
        }

        PasswordVerificationResult result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Results.Json(new { error = "Invalid email or password, KUSH JE TI IDENTIFIKOHU" }, statusCode: 401);
        }

        await SignIn(context, user);
        return Results.Ok(UserDto.From(user));
    }

    // POST /api/auth/logout
    public static async Task Logout(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.Response.StatusCode = 204; // 204 = done
    }

    // puts the user id inside the auth cookie
    public static async Task SignIn(HttpContext context, User user)
    {
        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));

        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        ClaimsPrincipal principal = new ClaimsPrincipal(identity);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

  
    // kto supozohet te funksionojn dhe per UserSelfin KTO QE FILLOJN NGA KJO
    public static string NormalizeEmail(string? email)
    {
        return (email ?? "").Trim().ToLowerInvariant();
    }

    // "emer", "@emer", " @emer " behen "@emer"
    public static string NormalizeHandle(string? handle)
    {
        string h = (handle ?? "").Trim();
        if (!h.StartsWith("@"))
        {
            h = "@" + h;
        }
        return h;
    }

    public static string? ValidateEmail(string email) //  254 max length of valid email in general
    {
        if (email.Length > 254 || !MailAddress.TryCreate(email, out _))
        {
            return "Enter a valid email address";
        }
        return null;
    }

    public static string? ValidateHandle(string handle)
    {
        // @ followed by 2-20 letters, numbers or underscores 
        if (!Regex.IsMatch(handle, "^@[A-Za-z0-9_]{2,20}$"))
        {
            return "Handle must be 2-20 letters, numbers or underscores";
        }
        return null;
    }

    public static string? ValidatePassword(string password) // adding symbols, capital letters etc
    {
        if (password.Length < 8)
        {
            return "Password must be at least 8 characters";
        }
        return null;
    }
}

public record SignupRequest(string? Email, string? Handle, string? Password);
public record LoginRequest(string? Email, string? Password);

// what we send back to the browser (never the password hash)
public record UserDto(int Id, string Name, string Handle, string Email, DateTime CreatedAt) // dto eshte data trafsner object, per te cuar info tek broweseri per nje user por JO passwordhashin 
{
    public static UserDto From(User u)
    {
        return new UserDto(u.Id, u.Handle.TrimStart('@'), u.Handle, u.Email, u.CreatedAt);
    }
}