namespace DatacomApplicationAPI.Entities
{
    public class JobApplication
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime DateApplied { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Applied";
    }
}
