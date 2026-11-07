using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asreyion.Core.Administration.Controllers;

/// <summary>
/// Displays administrative tools and registered hook information.
/// </summary>
[Area("Administration"), Authorize(Roles = "Administrator")]
public class DashboardController : Controller
{
    /// <summary>
    /// Displays the administration dashboard.
    /// </summary>
    /// <returns>The dashboard view.</returns>
    [Route("administration/dashboard")]
    public IActionResult Index() 
        => this.View();
}
