using Microsoft.AspNetCore.Mvc;
using MVCFrontTemplate.Data;

namespace MVCFrontTemplate.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HomeController(AppDbContext context)
        {
            _appDbContext = context;
        }

        public IActionResult Index()
        {   
            var services = _appDbContext.Services.ToList();
            return View(services);
        }
    }
}