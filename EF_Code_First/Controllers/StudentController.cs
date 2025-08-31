using EF_Code_First.Data;
using EF_Code_First.Models;
using Microsoft.AspNetCore.Mvc;

namespace EF_Code_First.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Student> obj = _db.students.ToList();
            return View(obj);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student objStu)
        {
            if (ModelState.IsValid)
            {
                _db.students.Add(objStu);
                _db.SaveChanges();
                return RedirectToAction("Index", "Student");
            }
            return View();
        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Student? objStu = _db.students.FirstOrDefault(i => i.StudentID == id); 
            return View(objStu);
        }
        [HttpPost]
        public IActionResult Edit(Student objStu)
        {
            if (ModelState.IsValid)
            {
                _db.students.Update(objStu);
                _db.SaveChanges();
                return RedirectToAction("Index", "Student");
            }
            return View();
        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Student? objStu = _db.students.Find(id);
            if (objStu == null)
            {
                return NotFound();
            }
            return View(objStu);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            Student objStu = _db.students.Find(id);
            if (objStu == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _db.students.Remove(objStu);
                _db.SaveChanges();
                return RedirectToAction("Index","Student");
            }
            return View();
        }
    }
}
