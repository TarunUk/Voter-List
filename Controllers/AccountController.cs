using Microsoft.AspNetCore.Mvc;
using VoterList.Models;
using System.Linq;

namespace VoterList.Controllers
{
    public class AccountController : Controller
    {
        private readonly RegisterDb _db;

        public AccountController(RegisterDb db)
        {
            _db = db;
        }

        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            var user = _db.RegisterTable
                .FirstOrDefault(x => x.VoterId.ToUpper() == model.VoterId.ToUpper()
                                  && x.Password == model.Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Dashboard", "Account");
            }

            ViewBag.Error = "Invalid Voter ID or Password";
            return View(model);
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(RegisterModel obj)
        {
            if (!ModelState.IsValid)
                return View(obj);

            obj.VoterId = obj.VoterId.ToUpper();
            _db.RegisterTable.Add(obj);
            _db.SaveChanges();

            TempData["SuccessMessage"] = "Registered Successfully!";
            return RedirectToAction("Login");
        }

        // DASHBOARD
        public IActionResult Dashboard()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = _db.RegisterTable.FirstOrDefault(x => x.Id == userId);
            return View(user);
        }

        // VIEW PROFILE
        public IActionResult ViewProfile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = _db.RegisterTable.FirstOrDefault(x => x.Id == userId);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        // VOTING STATUS
        public IActionResult VotingStatus()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = _db.RegisterTable.FirstOrDefault(x => x.Id == userId);
            return View(user);
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }



        public IActionResult RequestChange()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login");

            return View();
        }







        [HttpPost]
        public IActionResult SubmitRequest(ChangeRequest model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login");

            model.UserId = userId.Value;
            model.Status = "Pending";

            _db.ChangeRequests.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Dashboard");
        }






    }
}
