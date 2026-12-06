using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MemberViewModels;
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


        #region Index & Details
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsAsync(id, ct);

            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);
        }
        #endregion


        #region Create
        [HttpGet]

        //Member/Create
        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Cannot Create Member");

                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Succesfully";
            return RedirectToAction(nameof(Index));

        }
        #endregion

        #region Edit

        [HttpGet]

        public async Task<IActionResult> Edit([FromRoute] int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if(!result)
            {
                ModelState.AddModelError("", "Member Cannot be edited");

                return View(model);
            }

            TempData["SuccessMessage"] = "Member Edited Succesfully";

            return RedirectToAction(nameof(Index));
        }
        #endregion


        [HttpGet]

        public async Task<IActionResult>Delete([FromRoute]int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id,CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Failed to Delete Member";
            else
                TempData["SuccessMessage"] = "Succesfully Deleted Member";

          return  RedirectToAction(nameof(Index));
        }



        


    }
}
