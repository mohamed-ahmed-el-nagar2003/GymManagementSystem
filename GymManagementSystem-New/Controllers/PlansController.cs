using GymManagementSystem.DAL.Reposatiorys.Classes;
using GymManagementSystem.DAL.Reposatiorys.Interfaces;
using GymManagementSystem_New.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem_New.Controllers
{
    public class PlansController : Controller
    {
        //private readonly GymDbContext DbContext;

        private readonly IPlanReposatiory planReposatiory ;
        public PlansController(IPlanReposatiory reposatiory)
        {
           this.planReposatiory = reposatiory;  
        }




        // Index Action
        // Get BaseURL/Plans/Index  -> Listing All Plans

        public async Task<IActionResult>  Index(CancellationToken ct )
        {
           var Plans = await planReposatiory.GetAllAsync(ct: ct);
            return View(Plans);
        }

        // Details Action
        // Get BaseURL/Plans/Details/1

        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var Plan = await planReposatiory.GetByIdAsync(id , ct);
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
