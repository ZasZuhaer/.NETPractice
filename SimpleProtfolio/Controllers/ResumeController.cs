using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SimpleProtfolio.Models;

namespace SimpleProtfolio.Controllers
{
    public class ResumeController : Controller
    {
        // GET: Resume
        public ActionResult Bio()
        {
            return View();
        }
        public ActionResult Edu()
        {
            return View();
        }
        public ActionResult Projects()
        {
            return View();
        }
        public ActionResult References()
        {
            return View();
        }
        public ActionResult Instagram()
        {
            string link = "https://www.instagram.com/zaszuhaer";
            //return RedirectToAction("Contact", "Home");
            //return RedirectToAction("Edu");
            //return Redirect(link);
            ViewBag.Text = "Wasn't it supposed to open instagram link?";
            ViewBag.Link = link;

            Link instagram = new Link("Instagram", "zaszuhaer", "https://www.instagram.com/zaszuhaer");
            Link facebook = new Link("Facebook", "zuhaer927", "https://www.facebook.com/zuhaer927/");
            Link linkedin = new Link("LinkedIn", "zuhaer", "https://www.linkedin.com/in/zuhaer/");
            Link typearacer = new Link("TypeRacer", "zaszuhaer ", "https://data.typeracer.com/pit/profile?user=zaszuhaer");
            Link reddit =  new Link("Reddit", "zaszuhaer", "https://www.reddit.com/user/zaszuhaer/");

            List<Link> links = new List<Link>
            {
                instagram,
                facebook,
                linkedin,
                typearacer,
                reddit
            };

            return View(links);
        }

    }
}