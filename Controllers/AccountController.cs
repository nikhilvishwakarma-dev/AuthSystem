using AuthSystem.Models;
using Azure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AuthSystem.Controllers
{
    public class AccountController : Controller
    {
        public AuthSystemContext _context;
        public IWebHostEnvironment env;
        public AccountController(AuthSystemContext context, IWebHostEnvironment env)
        {
            _context = context;
            this.env = env;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult UserLogin()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                return RedirectToAction("UserProfile");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UserLogin(LoginModel std)
        {
            if (ModelState.IsValid)
            {


                var MyUser = await _context.SignUps.FirstOrDefaultAsync(x => x.Email == std.Email && x.Paswd == std.Paswd);
                if (MyUser != null)
                {
                    HttpContext.Session.SetString("UserName", MyUser.Email);
                    // TempData["SuccessLogin"] = "User Login Successful!";
                    return RedirectToAction("UserProfile");
                }
                else
                {
                    TempData["ErrorLogin"] = "Invalid Email or Password!";
                }
            }
            return View(std);
        }

        public async Task<IActionResult> UserProfile()
        {

            var sdata = HttpContext.Session.GetString("UserName");
            if (sdata != null)
            {
                var user = await _context.SignUps.Where(x => x.Email == sdata).FirstOrDefaultAsync();
                return View(user);
            }
            else
            {
                TempData["LoginFirst"] = "Login First !";
                return RedirectToAction("UserLogin");
            }
            

            return View();
        }

        public IActionResult AdminLogin()
        {
            if (HttpContext.Session.GetString("AdminName") != null)
            {
                return RedirectToAction("Dashboard");
            }
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(LoginModel adm)
        {
            if (ModelState.IsValid)
            {
                var admdata = await _context.SignUps.FirstOrDefaultAsync(a => a.Email == adm.Email && a.Paswd == adm.Paswd);


                if (admdata != null)
                {
                    HttpContext.Session.SetString("AdminName", admdata.Email);
                    return RedirectToAction("Dashboard");

                }
                else
                {
                    TempData["ErrorLogin"] = "Invalid Email or Password!";
                }
                //TempData["SuccessLogin"] = "Admin Login Successful!";

            }
            return View(adm);
        }

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("AdminName") != null)
            {
                var data = _context.SignUps.ToList();
                return View(data);
            }
            else
            {

                TempData["LoginFirst"] = "Login First !";
                 
                return RedirectToAction("AdminLogin");
            }

        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPassModel cpass)
        {
            if(ModelState.IsValid)
            {
                var cdata = await _context.SignUps.FirstOrDefaultAsync(x => x.Email == cpass.Email);
                if(cdata!=null)
                {
                    cdata.Paswd = cpass.CPaswd;
                    _context.Update(cdata);
                    await _context.SaveChangesAsync();
                    TempData["ResetPass"] = "Password Reset Successfully!";
                    return RedirectToAction("UserLogin");
                }
                else
                {
                    TempData["Error"] = "Email not found!";
                }
            }
            return View(cpass);
        }

        public IActionResult SignUp()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                
                return RedirectToAction("UserLogin");
            }
            else if (HttpContext.Session.GetString("AdminName") != null)
            {
                
                return RedirectToAction("AdminLogin");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUp std)
        {

            if (ModelState.IsValid)
            {
                if (std.ImageFile != null && std.ImageFile.Length > 0)
                {
                    var ext = Path.GetExtension(std.ImageFile.FileName).ToLower();
                    var size = std.ImageFile.Length;

                    if ((ext == ".jpg" || ext == ".jpeg" || ext == ".png") && size <= 2097152)
                    {
                        string folder = Path.Combine(env.WebRootPath, "images");

                        string filename = Guid.NewGuid().ToString() + "_" + std.ImageFile.FileName;

                        string filepath = Path.Combine(folder, filename);

                        using (FileStream fs = new FileStream(filepath, FileMode.Create))
                        {
                            std.ImageFile.CopyTo(fs);
                        }

                        std.Img = filename;
                    }
                    else
                    {
                        TempData["Ext_Error"] = "Image must be jpg, jpeg, png and less than 1MB";
                    }
                }

                await _context.SignUps.AddAsync(std);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Student Added Successfully!";

                TempData["Success"] = "Registration Successful! Please Login.";

                return RedirectToAction("UserLogin");

            }
            else
            {
                TempData["Validation_error"] = "Validation Error! Can not be Submit data!";
            }

            return View(std);
        }

        //public IActionResult Logout()
        //{
        //    return View();
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout(SignUp logout)
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                HttpContext.Session.Remove("UserName");
                TempData["Logout"] = "You Have Loged Out";
                return RedirectToAction("UserLogin");
            }
            else if (HttpContext.Session.GetString("AdminName") != null)
            {

                HttpContext.Session.Remove("AdminName");
                TempData["Logout"] = "You Have Loged Out";
                return RedirectToAction("AdminLogin");

            }
            return View();
        }


    }
}
