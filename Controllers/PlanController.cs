using GymManagementSystemNew.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemNew.Controllers
{
    public class PlanController : Controller
    {
        //1- Create Action
        //2- DataBase Connection Async Task

        private GymDbContext context = new();
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();

            return View(plans);
        }
    }
}
