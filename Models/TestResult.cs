using System;

namespace BelarusChronicles.Models
{
    public class TestResult
    {
        public int Id { get; set; }
        public string Era { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int Percentage { get; set; }
        public DateTime CompletedAt { get; set; }
        public string Mistakes { get; set; } = string.Empty; // JSON строка с ошибками
    }
}