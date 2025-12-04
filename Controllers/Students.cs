using System.Linq;
using System.Web.Mvc;
using StudentRegistration.Models;

namespace StudentRegistration.Controllers
{
    public class StudentsController : Controller
    {
        AppDbContext db = new AppDbContext();

        // INDEX + SEARCH
        public ActionResult Index(string search)
        {
            var students = db.Students.AsQueryable(); // IQueryable needed for search
            if (!string.IsNullOrEmpty(search))
            {
                students = students.Where(s => s.Name.Contains(search));
            }
            return View(students.ToList());
        }

        // CREATE
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(s);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(s);
        }

        // EDIT
        public ActionResult Edit(int id)
        {
            var student = db.Students.Find(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        [HttpPost]
        public ActionResult Edit(Student s)
        {
            if (ModelState.IsValid)
            {
                var studentInDb = db.Students.Find(s.Id);
                studentInDb.Name = s.Name;
                studentInDb.Age = s.Age;
                studentInDb.Email = s.Email;
                studentInDb.Course = s.Course;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(s);
        }

        // DELETE
        public ActionResult Delete(int id)
        {
            var student = db.Students.Find(id);
            if (student == null) return HttpNotFound();
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // DETAILS
        public ActionResult Details(int id)
        {
            var student = db.Students.Find(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }
    }
}
