using Microsoft.AspNetCore.Mvc;
using VoterList.Models;
using System.Linq;

namespace VoterList.Controllers
{
    public class AdminController : Controller
    {
        private readonly RegisterDb _db;

        public AdminController(RegisterDb db)
        {
            _db = db;
        }

        // ================= LOGIN =================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("Admin", "true");
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid Admin Credentials";
            return View();
        }

        // ================= DASHBOARD =================

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("Admin") == null)
                return RedirectToAction("Login");

            return View();
        }

        // ================= VIEW USERS =================

        public IActionResult ViewUsers()
        {
            if (HttpContext.Session.GetString("Admin") == null)
                return RedirectToAction("Login");

            var users = _db.RegisterTable.ToList();
            return View(users);
        }

        // ================= EDIT USER =================

        public IActionResult EditUser(int id)
        {
            if (HttpContext.Session.GetString("Admin") == null)
                return RedirectToAction("Login");

            var user = _db.RegisterTable.Find(id);

            if (user == null)
                return RedirectToAction("ViewUsers");

            return View(user);
        }

        [HttpPost]
        public IActionResult EditUser(RegisterModel model)
        {
            if (HttpContext.Session.GetString("Admin") == null)
                return RedirectToAction("Login");

            var user = _db.RegisterTable.Find(model.Id);

            if (user != null)
            {
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.State = model.State;
                user.Address = model.Address;

                _db.SaveChanges();
            }

            return RedirectToAction("ViewUsers");
        }

        // ================= VIEW CHANGE REQUESTS =================

        public IActionResult ViewRequests()
        {
            if (HttpContext.Session.GetString("Admin") == null)
                return RedirectToAction("Login");

            var requests = _db.ChangeRequests.ToList();
            return View(requests);
        }


        // ================ LogOut =============== // 
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ================= APPROVE REQUEST =================


        public IActionResult Approve(int id)
        {
            var request = _db.ChangeRequests.Find(id);

            if (request != null)
            {
                var user = _db.RegisterTable.Find(request.UserId);

                if (user != null)
                {
                    switch (request.FieldName)
                    {
                        case "FullName":
                            user.FullName = request.NewValue;
                            break;

                        case "DateOfBirth ":
                            user.DateOfBirth = DateTime.Parse(request.NewValue);
                            break;

                        case "AadhaarNumber":
                            user.Aadhaar = long.Parse(request.NewValue);
                            break;


                        case "Address":
                            user.Address = request.NewValue;
                            break;

                        case "State":
                            user.State = request.NewValue;
                            break;

                        case "Email":
                            user.Email = request.NewValue;
                            break;
                    }

                    request.Status = "Approved";
                    _db.SaveChanges();
                }
            }

            return RedirectToAction("ViewRequests");
        }

    }
}
