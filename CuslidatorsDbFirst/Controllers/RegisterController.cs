using AutoMapper;
using CuslidatorsDbFirst.DTOs;
using CuslidatorsDbFirst.EntityFramework;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;


namespace CuslidatorsDbFirst.Controllers
{
    public class RegisterController : Controller
    {
        Workout_Progress_TrackerEntities db = new Workout_Progress_TrackerEntities();
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<UserDTO, User>().ReverseMap();
            });
            return new Mapper(config);
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View(new UserDTO());
        }

        [HttpPost]
        public ActionResult Index(UserDTO userModel)
        {
            if (ModelState.IsValid)
            {
                User efuser = new User()
                {
                    name = userModel.name,
                    username = userModel.username,
                    email = userModel.email,
                    password = userModel.password,
                    date_of_birth = userModel.date_of_birth,
                    phone = userModel.phone,
                    address = userModel.address,
                    age =  userModel.age,
                    photo = userModel.photo
                };
                db.Users.Add(efuser);
                db.SaveChanges();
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