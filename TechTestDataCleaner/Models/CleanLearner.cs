namespace TechTestDataCleaner.Models
{
    public class CleanLearner
    {
        //Establishing cleaned values while accounting for nulls by forcing a value if not set by cleaning
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime StartDate { get; set; }
        public bool Active { get; set; }
        public string Course { get; set; } = "";
    }
}
