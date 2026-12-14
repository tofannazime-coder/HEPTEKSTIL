using System.Security.Claims;

namespace HEPTEKSTIL.Extensions;

public static class CartSessionKeys
{
    public static string GetCartKey(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated == true)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                return $"Cart_{userId}";
            }
        }

        return "Cart_Guest";
    }
}