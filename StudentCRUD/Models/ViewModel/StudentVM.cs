using System.ComponentModel.DataAnnotations;

namespace StudentCRUD.Models.ViewModel
{
    public class StudentVM
    {

        public int StudentId { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;

        [Display(Name = "Gender")]
        public string Gender { get; set; } = null!;

        [Display(Name ="Address")]
        public string Saddress { get; set; } = null!;

        [Display(Name = "Faculty")]
        public string Faculty { get; set; } = null!;

        [Display(Name = "Email")]
        public string Email { get; set; } = null!;

        [Display(Name = "Mobile Numer")]
        public string? MobileNumber { get; set; }

        public string CreatedBy { get; set; } = null!;

        public string? UpdatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public bool Active { get; set; }

        public virtual ICollection<Mark> Marks { get; set; } = new List<Mark>();
    }
}
