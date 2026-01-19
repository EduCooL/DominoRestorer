namespace DominoRestorer.Models
{
    public class TestHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public int TestTaskId { get; set; }
        public TestTask? TestTask { get; set; }

        public string SubmittedAnswer { get; set; } = string.Empty;
        public bool IsPassed { get; set; }
        public DateTime ExecutionDate { get; set; } = DateTime.UtcNow;

        public string? Notes { get; set; }
    }
}
