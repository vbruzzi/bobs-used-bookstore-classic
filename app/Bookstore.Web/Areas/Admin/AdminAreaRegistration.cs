using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;


namespace Bookstore.Web.Areas
{
    public static class AdminAreaRegistration
    {
        public static void RegisterArea(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapAreaControllerRoute(
                "Admin_default",
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new { action = "Index", id = "" },
                new[] { "Bookstore.Web.Areas.Admin.Controllers" });
        }
    }
}
