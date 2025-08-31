using Microsoft.AspNetCore.Mvc;
using Restful_WebAPI.Data;
using Restful_WebAPI.Models;

namespace Restful_WebAPI.Controllers
{
    // api/Employees/get/id
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }
        [HttpPost]
        [Route("Create")]
        public IActionResult Create([FromBody] Student objStu)
        {
            _db.Add(objStu);
            _db.SaveChanges();
            return Ok(objStu);
        }
        [HttpGet]
        [Route("GetAllStudent")]
        public IActionResult GetAllEmployee()
        {
            List<Student> objStu = _db.students.ToList();
            return Ok(objStu);
        }
        [HttpGet]
        [Route("GetById/{id:int}")]
        public IActionResult GetById(int id)
        {
            var objStu = _db.students.FirstOrDefault(e => e.StudentID == id);
            if (objStu == null)
            {
                return NotFound();
            }
            return Ok(objStu);
        }
        [HttpPut]
        [Route("Update/{id:int}")]
        public IActionResult Update(int id, Student objStu)
        {
            var stu = _db.students.Find(id);
            if (stu == null)
            {
                return NotFound();
            }
            stu.Name = objStu.Name;
            stu.TotalMarks = objStu.TotalMarks;

            _db.Update(stu);
            _db.SaveChanges();
            return Ok(stu);
        }
        [HttpDelete]
        [Route("Delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            var objStu = _db.students.Where(e => e.StudentID == id).FirstOrDefault();
            if (objStu == null)
            {
                return NotFound();
            }
            _db.students.Remove(objStu);
            _db.SaveChanges();
            return Ok(objStu);
        }
    }
}
