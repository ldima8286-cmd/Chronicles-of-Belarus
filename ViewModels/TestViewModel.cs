using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BelarusChronicles.Models;

namespace BelarusChronicles.ViewModels
{
    public class TestViewModel : INotifyPropertyChanged
    {
        private int _currentIndex = 0;
        private Question _currentQuestion;
        private string _feedback = "";
        private int _score = 0;
        private bool _testCompleted = false;
        private string _eraName;
        private ObservableCollection<string> _mistakes;
        private string _selectedAnswer = null;
        private bool _answerLocked = false;
        private ObservableCollection<Question> _questions;

        public ObservableCollection<Question> Questions { get; }

        public TestViewModel(ObservableCollection<Question> questions, string eraName)
        {
            _questions = questions;
            Questions = questions;
            _eraName = eraName;
            _mistakes = new ObservableCollection<string>();
            _currentQuestion = questions[0];
        }

        public Question CurrentQuestion
        {
            get => _currentQuestion;
            set { _currentQuestion = value; OnPropertyChanged(); }
        }

        public string SelectedAnswer
        {
            get => _selectedAnswer;
            set
            {
                if (_selectedAnswer == value) return;
                _selectedAnswer = value;
                OnPropertyChanged();
                if (!string.IsNullOrEmpty(value) && !_answerLocked && !_testCompleted)
                {
                    CheckAnswer(value);
                }
            }
        }

        public string Feedback
        {
            get => _feedback;
            set { _feedback = value; OnPropertyChanged(); }
        }

        public int Score
        {
            get => _score;
            set { _score = value; OnPropertyChanged(); }
        }

        public bool TestCompleted
        {
            get => _testCompleted;
            set { _testCompleted = value; OnPropertyChanged(); }
        }

        public string EraName => _eraName;

        public ObservableCollection<string> Mistakes => _mistakes;

        public int CurrentQuestionNumber => _currentIndex + 1;
        public int TotalQuestions => _questions.Count;
        public bool AnswerLocked => _answerLocked;

        private void CheckAnswer(string answer)
        {
            int selectedIndex = CurrentQuestion.Options.IndexOf(answer);

            if (selectedIndex == CurrentQuestion.CorrectAnswerIndex)
            {
                _score++;
                _feedback = $"✅ Правильно! {CurrentQuestion.Explanation}";
            }
            else
            {
                string correctAnswer = CurrentQuestion.Options[CurrentQuestion.CorrectAnswerIndex];
                string mistake = $"❌ Вопрос: {CurrentQuestion.Text}\n   Ваш ответ: {answer}\n   Правильный: {correctAnswer}\n   Пояснение: {CurrentQuestion.Explanation}\n";
                _mistakes.Add(mistake);
                _feedback = $"❌ Неправильно! Правильный ответ: {correctAnswer}\n{CurrentQuestion.Explanation}";
            }

            OnPropertyChanged(nameof(Feedback));
            OnPropertyChanged(nameof(Score));

            _answerLocked = true;
            OnPropertyChanged(nameof(AnswerLocked));
        }

        public void NextQuestion()
        {
            if (!_answerLocked || _testCompleted) return;

            _currentIndex++;

            if (_currentIndex < _questions.Count)
            {
                CurrentQuestion = _questions[_currentIndex];
                SelectedAnswer = null;
                _feedback = "";
                _answerLocked = false;
                OnPropertyChanged(nameof(SelectedAnswer));
                OnPropertyChanged(nameof(Feedback));
                OnPropertyChanged(nameof(AnswerLocked));
                OnPropertyChanged(nameof(CurrentQuestionNumber));
            }
            else
            {
                _testCompleted = true;
                _feedback = $"🏆 ТЕСТ ЗАВЕРШЁН!\n\nРезультат: {_score} из {TotalQuestions} ({_score * 100 / TotalQuestions}%)\n";

                if (_mistakes.Count > 0)
                {
                    _feedback += $"\n❌ Количество ошибок: {_mistakes.Count}\n\nПросмотрите ошибки для улучшения знаний!";
                }
                else
                {
                    _feedback += $"\n🌟 Отлично! Ни одной ошибки!";
                }

                OnPropertyChanged(nameof(Feedback));
                OnPropertyChanged(nameof(TestCompleted));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}