using System.Collections.Generic;
using System.Web.Http;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [RoutePrefix("api/students")]
    public class StudentsController : ApiController
    {
        private readonly ApplicationDbContext _context;

        public StudentsController()
        {
            _context = new ApplicationDbContext();
        }

        // GET: api/students
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllStudents()
        {
            var students = _context.GetAllStudents();
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetStudent(int id)
        {
            var student = _context.FindStudent(id);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        [Route("")]
        public IHttpActionResult AddStudent(Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.AddStudent(student);
            return Ok(student);
        }

        // PUT: api/students/1
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult UpdateStudent(int id, Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingStudent = _context.FindStudent(id);
            if (existingStudent == null)
                return NotFound();

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Class = student.Class;
            existingStudent.Email = student.Email;

            _context.UpdateStudent(existingStudent);
            return Ok(existingStudent);
        }

        // DELETE: api/students/1
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult DeleteStudent(int id)
        {
            var student = _context.FindStudent(id);
            if (student == null)
                return NotFound();

            _context.RemoveStudent(student);
            return Ok();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
