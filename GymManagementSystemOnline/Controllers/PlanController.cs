using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystemOnline.Controllers
{

    public class PlanController : Controller
    {


        private GymDbContext dbContext = new GymDbContext(); // Resolved By DI

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();

            return View(plans);
        }





        //baseUrl/Plan/IndexTest
        public IActionResult IndexTest()
        {
            return View();  //return View with same action Name : Views/Plan/IndexTest.cshtml

            //return View("Test"); //return View with  Name is test : Views / Plan / Test.cshtml

            //return View(new Member() { Id=10})

           // return View("Test", new Member() { Id = 10 });
        }

    }
}
