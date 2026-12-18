using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Admin {
    public class AreaRegistration : IAreaRegistration {
        public string AreaName => "Admin";

        public void RegisterArea(AreaRegistrationParameters parameters) {
            parameters.MapRoute("default", "Admin/{controller=Home}/{action=Index}/{id?}");
        }
    }
}