using MVC_lab_view.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_lab_view.Controllers
{
    public class AboutController : Controller
    {
        // GET: About
        public ActionResult Index()
        {
            Product[] products =
            {
                new Product
                {
                    Id = 1,
                    Name = "Sangam",
                    Price = 25.08f
                },
                new Product
                {
                    Id = 2,
                    Name = "test2",
                    Price = 30.04f
                }
            };
            return View(products);
        }
        public ActionResult View1()
        {
            return View("~/Views/Home/Index.cshtml");
        }

        public ActionResult View2()
        {
            return View("About1");
        }
        
    }
}