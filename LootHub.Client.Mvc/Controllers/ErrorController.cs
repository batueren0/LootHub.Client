using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Controllers;

[IgnoreAntiforgeryToken]
public class ErrorController : Controller
{
    public IActionResult Index(int code = 500)
    {
        Response.StatusCode = code;
        return View(code);
    }
}
