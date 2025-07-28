using SimpleProtfolio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SimpleProtfolio.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Register()
        {
            return View(new User());
        }
        [HttpPost]
        public ActionResult Register(User trialed) //receive value from form
        {
            if (ModelState.IsValid) {
                return RedirectToAction("Index", "Login"); //don't forget to use return keyword
            }
            return View(trialed);
        }
    }
}