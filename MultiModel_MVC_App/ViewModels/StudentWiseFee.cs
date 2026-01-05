using MultiModel_MVC_App.Models;

namespace MultiModel_MVC_App.ViewModels
{
    public class StudentWiseFee
    {
        public Student studentDetails { get; set; }
        public List<Fee>feesDetails { get; set; }
    }
}
