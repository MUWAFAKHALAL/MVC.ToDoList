using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC.ToDoList.Models;
using MVC.ToDoList.Services; 


namespace MVC.ToDoList.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller  
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly JwtService? jwtService; 

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, JwtService? jwtService = null)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.jwtService = jwtService;
        }

     
        [HttpGet]
        public IActionResult Login(string returnUrl = "")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe, string returnUrl = "")
        {
            ViewData["ReturnUrl"] = returnUrl;
            var result = await signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }
                return RedirectToAction("Index", "Home"); 
            }

            ModelState.AddModelError("", "Invalid login attempt.");
            return View();
        }

      
        [HttpGet]
        public IActionResult Register(string returnUrl = "")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); 
            }

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        [HttpPost("api/login")]
        public async Task<IActionResult> ApiLogin([FromBody] LoginApiModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            var result = await userManager.CheckPasswordAsync(user, model.Password);
            if (!result)
                return Unauthorized(new { message = "Invalid credentials." });

            var token = jwtService?.GenerateToken(user.Id, model.Email) ?? "";
            return Ok(new { token = token, user = new { id = user.Id, email = model.Email } });
        }

        [HttpPost("api/register")]
        public async Task<IActionResult> ApiRegister([FromBody] RegisterApiModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var token = jwtService?.GenerateToken(user.Id, model.Email) ?? "";
                return Ok(new { token = token, user = new { id = user.Id, email = model.Email } });
            }

            return BadRequest(new { message = "Registration failed", errors = result.Errors });
        }
    }

   

   
}