// Endpoint for handling "Urself" related requests 

using Microsoft.EntityFrameworkCore;

public static class MeEndpoints
{
    public static void Map(WebApplication app)
    {
        // RequireAuthorization = not logged in -> 401
        RouteGroupBuilder me = app.MapGroup("/api/me").RequireAuthorization();
        me.MapGet("/", GetMe);
        me.MapPut("/", UpdateMe);
    }

    // GET /api/me
    public static async Task<IResult> GetMe(AppDb db, HttpContext context)
    {
        User? user = await FindCurrentUser(db, context);
        if (user == null)
        {
            return Results.Json(new { error = "Not logged in" }, statusCode: 401);
        }
        return Results.Ok(UserDto.From(user));
    }

    // PUT /api/me 
    public static async Task<IResult> UpdateMe(UpdateMeRequest req, AppDb db, HttpContext context)
    {
        User? user = await FindCurrentUser(db, context);
        if (user == null)
        {
            return Results.Json(new { error = "Not logged in" }, statusCode: 401);
        }

        if (req.Email != null)
        {
            string email = AuthEndpoints.NormalizeEmail(req.Email);
            string? error = AuthEndpoints.ValidateEmail(email);
            if (error != null)
            {
                return Results.BadRequest(new { error = error });
            }
            if (await db.Users.AnyAsync(u => u.Email == email && u.Id != user.Id))
            {
                return Results.Conflict(new { error = "Email is already taken" });
            }
            user.Email = email;
        }

        if (req.Handle != null)
        {
            string handle = AuthEndpoints.NormalizeHandle(req.Handle);
            string? error = AuthEndpoints.ValidateHandle(handle);
            if (error != null)
            {
                return Results.BadRequest(new { error = error });
            }
            if (await db.Users.AnyAsync(u => u.Handle == handle && u.Id != user.Id))
            {
                return Results.Conflict(new { error = "Handle is already taken" });
            }
            user.Handle = handle;
        }

        await db.SaveChangesAsync();
        return Results.Ok(UserDto.From(user));
    }

    static async Task<User?> FindCurrentUser(AppDb db, HttpContext context)
    {
        int? id = CurrentUser.Id(context);
        if (id == null)
        {
            return null;
        }
        // null if the cookie points at a user that was deleted
        return await db.Users.FindAsync(id.Value);
    }
}

public record UpdateMeRequest(string? Email, string? Handle);