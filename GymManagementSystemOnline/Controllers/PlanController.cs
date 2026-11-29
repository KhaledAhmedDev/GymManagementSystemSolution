using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystemOnline.Controllers
{

    public class PlanController : Controller
    {

        #region Old ways [Before DI]

        // private GymDbContext dbContext = new GymDbContext(); // Resolved By DI

        // private PlanRepository planRepository = new PlanRepository();

        //private IPlanRepository planRepository = new PlanRepository(); 
        #endregion





        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)  // object
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var plans = await dbContext.Plans.ToListAsync();

            var plans = await _planRepository.GetAllAsync(ct);

            return View(plans);
        }


        #region ViewData-ViewBag

        //Send extra data between Controller and View
        // use Same storage

        // ViewData[x]=10
        //ViewBag.X=20

        //Both available in same http request [No redirection will not survive]


        // Send data from Controller to View
        //Send data from View to Layout
        // Send data from View to partial view


        //View Data 
        //ViewData Dictionry [Key]=value;
        //Required to retreive value inside key sometimes i need explicit casting


        //Viewbag
        //Dynamic Resolver at run time
        //No explicit casting needed 
        #endregion


        #region Temp Data

        //Transfer Extra Infromation from Controller to View
        // But if theere is a redirection [ TempData will live] with its value
        // Stored in Cookie / Session

        //Send success message / Error Message

        // TempData[key]=value
        //Redirect To another request


        //Once is read by View : Data erased [key-value]

        //.Peek () read key-value with removing it -
        //Keep key-value is kept to the next request [once happen key-value erased]


        #endregion


        [HttpGet]

        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id,ct);

            // Plan is null => no edit
            //Plan isInActive =>No Edit
            // Plan has active Memberships => No edit

            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This PLAN CANNOT BE Updated Because either not active or not found";
                return RedirectToAction(nameof(Index));
            }

            // retreive Memberships has PlanId , Check EndDate>DateTime.Now

            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now,ct);

            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan cannot be edit because it has active memberships";
                return RedirectToAction(nameof(Index));
            }


            return View(plan);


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
