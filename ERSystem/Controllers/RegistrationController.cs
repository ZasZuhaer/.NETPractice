using ERSystem.EF;
using ERSystem.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ERSystem.Controllers
{
    public class RegistrationController : Controller
    {
        ERSContext db = new ERSContext();

        // GET: Registration
        public ActionResult Index()
        {
            List<Event> events = db.Events.ToList();
            return View(events);
        }
    }
}