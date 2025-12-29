using CostmerWebSite.Models;
using CustomerWebSite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using System.Threading.Tasks;

namespace CostmerWebSite.Controllers
{
  public class HomeController : Controller
  {
    private readonly ILogger<HomeController> _logger;

    NorthwindContext _context;

    IMemoryCache _cache;

    public HomeController(ILogger<HomeController> logger, NorthwindContext context, IMemoryCache cache)
    {
      _logger = logger;
      _context = context;
      _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
      ViewBag.Fuen2025 = "全端班";
      //ViewBag資料型態可變動，在View裡面用@開頭呼叫此參數
      ViewBag.Fuen2025 = 100;
      Customer c = await _context.Customers.FindAsync("ALFKI");
      ViewBag.ALFKI = c;
      //ViewBag.CustomerCountry = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
      ViewData["CustomerCountry"] = new SelectList(_context.Customers.Select(c => c.Country).Distinct());
      ViewBag.JavaScript = $"alert('客戶總數:{_context.Customers.Count()}人')";
      HttpContext.Session.SetString("Session鍵", "Session值254");
      MemoryCacheEntryOptions cacheOptions = new MemoryCacheEntryOptions();
      cacheOptions.SetSlidingExpiration(TimeSpan.FromDays(1));
      cacheOptions.SetPriority(CacheItemPriority.Normal);
      _cache.Set<Customer>("Cache鍵", c);

      CookieOptions cookieOptions = new CookieOptions();
      cookieOptions.Expires = DateTime.Now.AddYears(30);
      cookieOptions.HttpOnly = true;
      cookieOptions.Secure = true;
      Response.Cookies.Append("Cookiekey", "Cookie值", cookieOptions);
      return View();
    }

    public IActionResult Privacy()
    {
      string? SessionValue = HttpContext.Session.GetString("Session鍵");
      if (SessionValue != null)
      {
      }
      Customer c = _cache.Get<Customer>("Cache鍵");
      if (c!=null)
      {
      }
      string CookieValue = Request.Cookies["Cookiekey"];
      if (CookieValue != null)
      { 
      }
      return View();
    }
    public IActionResult Customers()
    {
      //自己new一個新物件來確認 檔案NorthwindContext.cs 的OnConfiguring是否設定成功
      NorthwindContext MyContext = new NorthwindContext();
      return View(MyContext.Customers);

      //return View(_context.Customers.ToList()); //Customers.cshtml
      //Customers.cshtml
    }

    public IActionResult Contact()
    {
      return View();  //Contact.cshtml
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact([Bind("Name,Email,Phone")] ContactViewModel cvm)
    {
      if (ModelState.IsValid)  //Server資料驗證通過
      {
        //處理==>寫入資料庫
        //如果驗證成功，跑到Index頁面
        TempData["Password"] = "12345";
        return RedirectToAction("Index", "Home"); //這裡是下一個Request(上一個ViewBag獲得的資訊已被清除)
      }
      return View(cvm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
      return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
  }
}
