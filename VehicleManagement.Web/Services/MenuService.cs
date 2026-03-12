using System.Security.Claims;

namespace VehicleManagement.Web.Services;

public class MenuService
{
    public record MenuItem(string Title, string? Url, string? Icon, string[] Roles, List<MenuItem>? Children = null);

    private static readonly List<MenuItem> MenuItems =
    [
        new MenuItem("Dashboard", "/", "bi-speedometer2", ["SuperAdmin", "Admin", "User"]),
            new MenuItem("Master", null, "bi-gear", ["SuperAdmin", "Admin", "User"], [
            new MenuItem("Vehicle", "/Vehicle", "bi-truck", ["SuperAdmin", "Admin", "User"]),
            new MenuItem("Material", "/Material", "bi-box-seam", ["SuperAdmin", "Admin", "User"]),
            new MenuItem("Project", "/Project", "bi-folder", ["SuperAdmin", "Admin", "User"]),
            new MenuItem("Company", "/Company", "bi-building", ["SuperAdmin", "Admin", "User"]),
            new MenuItem("Employee", "/Employee", "bi-person", ["SuperAdmin", "Admin", "User"])
        ]),
        new MenuItem("Vehicle Operation", null, "bi-gear-wide-connected", ["SuperAdmin", "Admin", "User"], [
            new MenuItem("Trips / Assignments", "/VehicleOperation/Trip", "bi-signpost-split", ["SuperAdmin", "Admin", "User"])
        ])
    ];

    public List<MenuItem> GetMenuForUser(ClaimsPrincipal user)
    {
        if (!user.Identity?.IsAuthenticated ?? true)
            return [];

        var userRoles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToHashSet();

        return FilterMenuByRole(MenuItems, userRoles);
    }

    private static List<MenuItem> FilterMenuByRole(List<MenuItem> items, HashSet<string> userRoles)
    {
        var result = new List<MenuItem>();
        foreach (var item in items)
        {
            if (!item.Roles.Any(r => userRoles.Contains(r)))
                continue;

            var filteredChildren = item.Children != null
                ? FilterMenuByRole(item.Children, userRoles)
                : null;

            if (filteredChildren != null && filteredChildren.Count == 0 && item.Url == null)
                continue;

            result.Add(new MenuItem(item.Title, item.Url, item.Icon, item.Roles, filteredChildren));
        }
        return result;
    }
}
