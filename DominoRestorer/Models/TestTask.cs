using System;
using System.Collections.Generic;

namespace DominoRestorer.Models
{
    public class TestTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; 
        public string InputRequirements { get; set; } = string.Empty;
        public string OutputRequirements { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<TestCase> TestCases { get; set; } = new();
    }

    public class TestCase
    {
        public int Id { get; set; }
        public int TestTaskId { get; set; }
        public TestTask? TestTask { get; set; }
        public string InputData { get; set; } = string.Empty;
        public string OutputData { get; set; } = string.Empty;
    }
}