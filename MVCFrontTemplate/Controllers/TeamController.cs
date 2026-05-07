using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCFrontTemplate.Data;
using System.Threading.Tasks;

namespace MVCFrontTemplate.Controllers
{
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;

        public TeamController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var teamMembers = await _context.TeamMembers
                                            .Include(t => t.SocialMedias)
                                            .ToListAsync();

            return View(teamMembers);
        }
    }
}