using Microsoft.AspNetCore.Mvc;

namespace SellersMVC.Controllers
{
    public class SellerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
