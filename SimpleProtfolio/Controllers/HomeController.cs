using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SimpleProtfolio.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Bio()
        {
            ViewBag.Message = "Biography";
            return View();
        }

        public ActionResult Edu() 
        {
            ViewBag.Message = "Education";
            return View();
        }

        public ActionResult Projects()
        {
            ViewBag.Message = "Ongoing and Completed Projects";
            return View();
        }

        public ActionResult References()
        {
            ViewBag.Message = "Your References";
            return View();
        }
    }
}