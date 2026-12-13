using GymManagementSystemOnline.Entities.Identity;
using GymManagementSystemOnline.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemOnline.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser>userManager,SignInManager<ApplicationUser>signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]

        public IActionResult Login() => View();


        [HttpPost]


        //  6

        public async Task<IActionResult>Login(LoginViewModel model,CancellationToken ct)
        {
            //1-Model Validation
            if (!ModelState.IsValid)
                return View(model);

            //validate on user existence
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                //3-Check Password 
                //succeded =>generate cookie
                //password wrong : lockout mecahnism after attempts [5]

                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if(result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)  // IsLockedOut =.> filled with true if you have right email and right password but your account is locked eithin 5 minutes
                {
                    ModelState.AddModelError("", "Account Locked out Try again later");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Email or password may be invalid");
            return View(model);

           

            //4-Generate Cookie
        }


    }
}
