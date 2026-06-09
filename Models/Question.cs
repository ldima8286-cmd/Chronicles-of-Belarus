using System.Collections.Generic;
using System.Text.Json;

namespace BelarusChronicles.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int CorrectAnswerIndex { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public string Era { get; set; } = string.Empty;

        // Поле для хранения JSON в БД
        public string OptionsText { get; set; } = "[]";

        // Свойство для удобной работы с опциями
        public List<string> Options
        {
            get => string.IsNullOrEmpty(OptionsText)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(OptionsText) ?? new List<string>();
            set => OptionsText = JsonSerializer.Serialize(value);
        }
    }
}