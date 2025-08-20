using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using CuslidatorsDbFirst.DTOs;

namespace CuslidatorsDbFirst.Controllers
{
    public class RegisterController : Controller
    {
        // GET: Register

        [HttpGet]
        public ActionResult Index()
        {
            return View(new User());
        }

        [HttpPost]
        public ActionResult Index(User userModel)
        {
            if (ModelState.IsValid)
            {
                TempData["Message"] = "Registration successful. You can login";
                return RedirectToAction("Login");
            }
            return View(userModel);
        }

        public ActionResult Login()
        {
            return View();
        }
    }
}