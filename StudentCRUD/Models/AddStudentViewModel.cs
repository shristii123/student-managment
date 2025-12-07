using System.ComponentModel.DataAnnotations;

namespace StudentCRUD.Models
{
    public class AddStudentViewModel
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot be longer than 50 characters.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; } = null!;

       
        [Required(ErrorMessage = "Address is required.")]
        [Display(Name = "Address")]
        [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters.")]

        
        public string Saddress { get; set; } = null!;

        [Required(ErrorMessage = "Faculty is required.")]
        
        public string Faculty { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = null!;

        [StringLength(10, ErrorMessage = "Mobile number must be 10 digits.", MinimumLength = 10)]
        [RegularExpression(@"^98\d{8}$", ErrorMessage = "Mobile number must start with 98 and contain exactly 10 digits.")]
        public string? MobileNumber { get; set; }

 
        //public string CreatedBy { get; set; } = null!;

        //public string? UpdatedBy { get; set; }

        //public DateTime? CreatedOn { get; set; }

        //public DateTime? UpdatedOn { get; set; }

        //public bool Active { get; set; }

        public virtual ICollection<Mark> Marks { get; set; } = new List<Mark>();
    }
}
