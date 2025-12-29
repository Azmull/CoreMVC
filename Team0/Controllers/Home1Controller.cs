using Microsoft.AspNetCore.Mvc;

namespace Team0.Controllers
{
  public class Home1Controller : Controller
  {
    public IActionResult Index()
    {
      return View();
    }
  }
}
