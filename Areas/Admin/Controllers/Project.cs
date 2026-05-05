using Admin_Task.DAL.Contexts;
using Admin_Task.Models;
using Admin_Task.Models.Base;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Admin_Task.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Project> projects = _db.Projects.ToList();
            return View(projects);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Project projects)
        {
            if (!ModelState.IsValid) return View();
            _db.Projects.Add(projects);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }



        #region Hard Delete
        //[HttpPost]
        //public IActionResult Delete(int id)
        //{
        //    Projects projects = _db.Projects.Find(id);
        //    _db.Projects.Remove(projects);
        //    _db.SaveChanges();
        //    return RedirectToAction(nameof(Index));
        //}
        #endregion

        // Soft Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Project projects = _db.Projects.Find(id);
            projects.IsDeleted = true;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Restore
        [HttpPost]
        public IActionResult Restore(int id)
        {
            Project projects = _db.Projects.Find(id);
            projects.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        //Update
        public IActionResult Update(int id)
        {
            Project projects = _db.Projects.Find(id);
            return View(projects);
        }

        [HttpPost]
        public IActionResult Update(Project projects)
        {
            if (!ModelState.IsValid) return View(projects);
            Project oldprojects = _db.Projects.Find(projects.Id);
            oldprojects.Title = projects.Title;
            oldprojects.Category = projects.Category;
            oldprojects.ImageUrl = projects.ImageUrl;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}