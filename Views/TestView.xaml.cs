using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BelarusChronicles.Models;
using BelarusChronicles.Services;
using System.Text.Json;
using System;

namespace BelarusChronicles.Views
{
    public partial class TestView : UserControl
    {
        private ObservableCollection<Question> _questions;
        private int _currentIndex = 0;
        private int _score = 0;
        private bool _answerLocked = false;
        private bool _testCompleted = false;
        private string _eraName;
        private ObservableCollection<string> _mistakes;
        private readonly DatabaseService _dbService;

        public TestView(ObservableCollection<Question> questions, string eraName, DatabaseService dbService)
        {
            InitializeComponent();
            _questions = questions;
            _eraName = eraName;
            _mistakes = new ObservableCollection<string>();
            _dbService = dbService;

            EraTitle.Text = _eraName;
            TotalQuestions.Text = _questions.Count.ToString();

            LoadQuestion();
        }

        private async void SaveTestResult()
        {
            var result = new TestResult
            {
                Era = _eraName,
                Score = _score,
                TotalQuestions = _questions.Count,
                Percentage = _score * 100 / _questions.Count,
                CompletedAt = DateTime.Now,
                Mistakes = JsonSerializer.Serialize(_mistakes)
            };

            await _dbService.SaveTestResultAsync(result);
        }

        private void LoadQuestion()
        {
            if (_currentIndex >= _questions.Count)
            {
                _testCompleted = true;
                SaveTestResult();

                FeedbackText.Text = $"🏆 ТЕСТ ЗАВЕРШЁН!\n\nРезультат: {_score} из {_questions.Count} ({_score * 100 / _questions.Count}%)\n";
                if (_mistakes.Count > 0)
                    FeedbackText.Text += $"\n❌ Ошибок: {_mistakes.Count}\n\nПросмотрите ошибки справа!";
                else
                    FeedbackText.Text += "\n🌟 Отлично! Ни одной ошибки!";
                NextButton.IsEnabled = false;
                return;
            }

            QuestionProgress.Text = $"Вопрос {_currentIndex + 1} из {_questions.Count}";

            var q = _questions[_currentIndex];
            QuestionText.Text = q.Text;

            OptionsPanel.Children.Clear();
            for (int i = 0; i < q.Options.Count; i++)
            {
                var radio = new RadioButton
                {
                    Content = q.Options[i],
                    GroupName = "Options",
                    Margin = new Thickness(5),
                    Padding = new Thickness(8),
                    FontSize = 14,
                    Tag = i
                };
                radio.Checked += Option_Checked;
                OptionsPanel.Children.Add(radio);
            }

            _answerLocked = false;
            NextButton.IsEnabled = false;
            FeedbackText.Text = "Выберите вариант ответа...";
            UpdateScore();
        }

        private void Option_Checked(object sender, RoutedEventArgs e)
        {
            if (_answerLocked || _testCompleted) return;

            var radio = sender as RadioButton;
            int selectedIndex = (int)radio.Tag;
            var q = _questions[_currentIndex];

            _answerLocked = true;

            // Блокируем все radio
            foreach (RadioButton rb in OptionsPanel.Children)
            {
                rb.IsEnabled = false;
            }

            if (selectedIndex == q.CorrectAnswerIndex)
            {
                _score++;
                FeedbackText.Text = $"✅ Правильно! {q.Explanation}";
            }
            else
            {
                string correct = q.Options[q.CorrectAnswerIndex];
                string mistake = $"❌ {q.Text}\n   Ответ: {q.Options[selectedIndex]}\n   Правильно: {correct}\n   {q.Explanation}\n";
                _mistakes.Add(mistake);
                UpdateMistakesPanel();
                FeedbackText.Text = $"❌ Неправильно! Правильный ответ: {correct}\n{q.Explanation}";
            }

            UpdateScore();
            NextButton.IsEnabled = true;
        }

        private void UpdateScore()
        {
            ScoreValue.Text = _score.ToString();
        }

        private void UpdateMistakesPanel()
        {
            MistakesCount.Text = $"Ошибок: {_mistakes.Count}";
            MistakesPanel.Children.Clear();
            foreach (var mistake in _mistakes)
            {
                var border = new Border
                {
                    Background = System.Windows.Media.Brushes.LightPink,
                    Padding = new Thickness(10),
                    CornerRadius = new CornerRadius(5),
                    Margin = new Thickness(0, 5, 0, 5)
                };
                var text = new TextBlock
                {
                    Text = mistake,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 12
                };
                border.Child = text;
                MistakesPanel.Children.Add(border);
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_answerLocked || _testCompleted) return;

            _currentIndex++;
            _answerLocked = false;
            LoadQuestion();
        }
    }
}