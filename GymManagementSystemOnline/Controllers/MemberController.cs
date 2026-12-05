using GymManagementSystemOnline.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemOnline.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
           _memberService = memberService;
        }


        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]

        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsAsync(id, ct);

            if(memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);
        }

    }
}
