using Eterna101.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Eterna101.Controllers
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
            var members = await _context.TeamMembers
                .Include(t => t.SocialMediaLinks)
                .ToListAsync();
            return View(members);
        }
    }
}
