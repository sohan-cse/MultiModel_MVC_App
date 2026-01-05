using Microsoft.AspNetCore.Mvc;
using MultiModel_MVC_App.Models;
using MultiModel_MVC_App.ViewModels;

namespace MultiModel_MVC_App.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentInfoDbContext _context;

        public StudentController(StudentInfoDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Search(int? id)
        {
            if(id!=null)
            {
                CourseWiseStudent courseWiseStudent = new CourseWiseStudent();
                courseWiseStudent.courseDetails = _context.Courses.FirstOrDefault(item => item.CourseId == id);
                if (courseWiseStudent.courseDetails != null)
                {
                    courseWiseStudent.studentDtails = _context.Students.Where(item => item.CourseId == id).ToList();
                    return View(courseWiseStudent);
                }
                TempData["message"] = "Invalid Student Id";
                return RedirectToAction("Index","Home");
            }
            TempData["message"] = "Student Id cannot be null.......";
            return RedirectToAction("Index","Home");
        }

        [HttpGet]
        public IActionResult SearchFees(int? id)
        {
            if (id != null)
            {
                StudentWiseFee studentWiseFee = new StudentWiseFee();
                studentWiseFee.studentDetails = _context.Students.FirstOrDefault(item => item.StudentId == id);
                if(studentWiseFee.studentDetails != null)
                {
                    studentWiseFee.feesDetails = _context.Fees.Where(item => item.StudentId == id).ToList();
                    return View(studentWiseFee);
                }
                TempData["message"] = "Invalid Student Id";
                return RedirectToAction("Index", "Home");
            }
            TempData["message"] = "Student Id cannot be null.......";
            return RedirectToAction("Index", "Home");
        }
    }
}
