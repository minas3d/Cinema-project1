
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Cinema_project.ViewModels;

    namespace Cinema_project.Controllers
    {
        public class AccountController : Controller
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly SignInManager<IdentityUser> _signInManager;

            public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
            {
                _userManager = userManager;
                _signInManager = signInManager;
            }

            // =================== Register ===================
            [HttpGet]
            public IActionResult Register() => View();

            [HttpPost]
            public async Task<IActionResult> Register(RegisterViewModel model)
            {
                if (!ModelState.IsValid) return View(model);

                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            // =================== Login ===================
            [HttpGet]
            public IActionResult Login() => View();

            [HttpPost]
            public async Task<IActionResult> Login(LoginViewModel model)
            {
                if (!ModelState.IsValid) return View(model);

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                ModelState.AddModelError("", "Invalid login attempt");
                return View(model);
            }

            // =================== Logout ===================
            [HttpPost]
            public async Task<IActionResult> Logout()
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Index", "Home");
            }

            // =================== Forgot Password ===================
            [HttpGet]
            public IActionResult ForgotPassword() => View();

            [HttpPost]
            public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
            {
                if (!ModelState.IsValid) return View(model);

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null) return RedirectToAction("ForgotPasswordConfirmation");

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);

                // هنا ممكن تبعت الميل للـ user بالـ resetLink
                // أو بس تعرضه في الصفحة للتجربة
                ViewBag.Link = resetLink; // للتجربة

                return RedirectToAction("ForgotPasswordConfirmation");
            }

            public IActionResult ForgotPasswordConfirmation() => View();

            // =================== Reset Password ===================
            [HttpGet]
            public IActionResult ResetPassword(string token, string email)
            {
                if (token == null || email == null) return RedirectToAction("Index", "Home");
                var model = new ResetPasswordViewModel { Token = token, Email = email };
                return View(model);
            }

            [HttpPost]
            public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
            {
                if (!ModelState.IsValid) return View(model);

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null) return RedirectToAction("ResetPasswordConfirmation");

                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
                if (result.Succeeded) return RedirectToAction("ResetPasswordConfirmation");

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            public IActionResult ResetPasswordConfirmation() => View();
        }
    }


