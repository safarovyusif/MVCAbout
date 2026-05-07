using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCFrontTemplate.Data;
using System.Threading.Tasks;

namespace MVCFrontTemplate.ViewComponents
{
    public class AboutViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public AboutViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var About = await _context.Services.ToListAsync();
            return View(About);
        }
    }
}