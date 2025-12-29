using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            //建構函式
            _logger = logger; 
        }

        public IActionResult Index()
        {
            //處理user操作view的函式，叫做action函式
            //()內沒有值，預設抓Index.cshtml
            return View();  //生成HTML文件
        }

        public IActionResult Privacy()
        {
            //int x = 0;
            //int y =10;
            //int z=y/x;
            return View();  //Privacy.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
