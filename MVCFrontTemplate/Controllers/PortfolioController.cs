using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCFrontTemplate.Data;

namespace MVCFrontTemplate.Controllers;

public class PortfolioController : Controller
{
    private readonly AppDbContext _context;

    public PortfolioController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var portfolios = await _context.Portfolios.Include(p => p.Category).ToListAsync();
        ViewBag.Categories = await _context.Categories.ToListAsync();

        return View(portfolios);
    }

    public async Task<IActionResult> Details(int id)
    {
        var portfolio = await _context.Portfolios
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (portfolio == null) return NotFound();

        return View(portfolio);
    }
}