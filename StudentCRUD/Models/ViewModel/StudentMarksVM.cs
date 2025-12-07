using System.ComponentModel.DataAnnotations;

namespace StudentCRUD.Models.ViewModel
{
    public class StudentMarksVM
    {
        public int StudentId { get; set; }

        [Display(Name = "Name")]
        public string StudentName { get; set; } = null!;

        [Display(Name = "Gender")]
        public string Gender { get; set; } = null!;

        [Display(Name = "Address")]
        public string Saddress { get; set; } = null!;

        public List<MarksVM> Marks { get; set; } = new List<MarksVM>();
    }
}
