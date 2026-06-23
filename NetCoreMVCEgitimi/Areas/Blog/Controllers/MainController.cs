using Microsoft.AspNetCore.Mvc;

namespace NetCoreMVCEgitimi.Areas.Blog.Controllers
{
    public class MainController : Controller
    {
        [Area("Blog")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
