using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Web.Services;

namespace VehicleManagement.Web.ViewComponents;

public class SidebarMenuViewComponent : ViewComponent
{
    private readonly MenuService _menuService;

    public SidebarMenuViewComponent(MenuService menuService)
    {
        _menuService = menuService;
    }

    public IViewComponentResult Invoke()
    {
        var menuItems = _menuService.GetMenuForUser(HttpContext.User);
        return View(menuItems);
    }
}
