using MultiModel_MVC_App.Models;

namespace MultiModel_MVC_App.ViewModels
{
    public class CourseWiseStudent
    {
        public Course? courseDetails { get; set; }
        public List<Student>? studentDtails {  get; set; }
    }
}
