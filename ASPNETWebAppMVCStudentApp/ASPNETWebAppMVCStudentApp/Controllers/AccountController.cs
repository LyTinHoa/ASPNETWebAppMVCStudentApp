using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ASPNETWebAppMVCStudentApp.Controllers
{
    public class AccountController : Controller
    {
        private SchoolDBEntities db = new SchoolDBEntities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.tblUsers.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                Session["LoggedUser"] = user.Username;

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password. Please try again.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
