using ProjectMVC.Context;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectMVC.Controllers
{
    public class MenuController : Controller
    {
        private HotelManagementContext Model = new HotelManagementContext();
        // GET: Menu
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Photo(HttpPostedFileBase photo)
        {
            if (photo != null && photo.ContentLength > 0)
            {
                // Save the uploaded photo to a location
                string fileName = Path.GetFileName(photo.FileName);
                string filePath = Path.Combine(Server.MapPath("Uploads"), fileName);
                photo.SaveAs(filePath);

                
                return RedirectToAction("Success");
            }

            return RedirectToAction("Index");
        }

        public ActionResult Success()
        {
            return View();
        }

        // GET: Menu/Details/5
        public ActionResult Details(int? id)
        {
            return View();
        }

        // GET: Menu/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Menu/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Menu/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Menu/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Menu/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Menu/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
