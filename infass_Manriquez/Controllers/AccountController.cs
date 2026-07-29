using infass_Manriquez.Models;
using Microsoft.AspNetCore.Mvc;

namespace infass_Manriquez.Controllers
{
    public class AccountController : Controller
    {
        DBModel model = new DBModel();

        // ================= LOGIN =================
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("User") != null)
            {
                ViewBag.AlreadyLoggedIn = true;
                ViewBag.FullName = HttpContext.Session.GetString("FullName");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.UsernameError = "Username is required.";
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.PasswordError = "Password is required.";
            }

            if (ViewBag.UsernameError != null || ViewBag.PasswordError != null)
            {
                return View();
            }

            // FIXED: use DBModel.Users
            var user = DBModel.Users

                .FirstOrDefault(x => x.Username == username);

            if (user == null)
            {
                ViewBag.UsernameError = "Username does not exist.";
                return View();
            }

            if (user.Password != password)
            {
                ViewBag.PasswordError = "Incorrect password.";
                return View();
            }

            HttpContext.Session.SetString("User", user.Username);
            HttpContext.Session.SetString("FullName", user.FullName);

            return RedirectToAction("Index", "Home");
        }


        // ================= REGISTER =================
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(
     string Name,
     string Email,
     string Gender,
     int Age,
     string Address,
     string Username,
     string Password)
        {
            string[] question =
            {
              "Name",
              "Email",
              "Gender",
              "Age",
              "Address",
              "Username",
              "Password"
    };

            object[] answer =
            {
             Name,
            Email,
            Gender,
            Age,
            Address,
            Username,
            Password
    };

            DBModel model = new DBModel();

            //return Content(model.Insert(question, answer, "User"));
            return Content(model.ViewAll("Product"));
        }


    }
}
   