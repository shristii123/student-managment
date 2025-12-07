namespace StudentCRUD.Models.ViewModel
{
    public class GuardianVM
    {
        public int GuardianId { get; set; }

        public int StudentId { get; set; }

        public string GuardianName { get; set; } = null!;

        public string ContactNumber { get; set; } = null!;

        public string Relationship { get; set; } = null!;

        public virtual Student Student { get; set; } = null!;
    }
}
