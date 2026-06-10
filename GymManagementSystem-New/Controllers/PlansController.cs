using GymManagementSystem_New.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem_New.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext DbContext;

        public PlansController()
        {
            DbContext = new GymDbContext();    
        }

        // Index Action
        // Get BaseURL/Plans/Index  -> Listing All Plans

        public async Task<IActionResult>  Index()
        {
           var Plans = await DbContext.Plans.ToListAsync();
            return View(Plans);
        }

        // Details Action
        // Get BaseURL/Plans/Details/1

        public async Task<IActionResult> Details(int id)
        {
            var Plan = await DbContext.Plans.FindAsync(id);
            if (Plan == null) 
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(Plan);
            }
        }
    }
}
