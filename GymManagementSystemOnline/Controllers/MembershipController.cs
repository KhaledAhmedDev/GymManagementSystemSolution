using GymManagementSystemOnline.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemOnline.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MembershipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }


        [HttpGet]

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }
 
    }
}
