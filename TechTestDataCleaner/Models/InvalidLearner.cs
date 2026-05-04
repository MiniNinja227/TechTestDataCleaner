namespace TechTestDataCleaner.Models
{
    public class InvalidLearner
    {
        // Intialise
        public RawLearner RawData { get; set; } = new();
        public string Reason { get; set; } = "";
    }
}
