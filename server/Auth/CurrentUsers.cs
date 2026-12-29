using System.Security.Claims; // kjo eshte per authentication eshte interesante dhe hyn ne pune

public static class CurrentUser
{
    public static int? Id(HttpContext context)
    {
        string? value = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(int.TryParse(value,out int id))
        {
            return id;
        }
        return null;
    }
}
// kjo ben return id kur ben login useri, dhe null nese nuk ben 