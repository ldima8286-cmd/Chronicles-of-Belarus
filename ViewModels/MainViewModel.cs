using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Controls;
using BelarusChronicles.Models;
using BelarusChronicles.Services;

namespace BelarusChronicles.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentContent;
        private string _selectedEra;
        private readonly DatabaseService _dbService;

        public ObservableCollection<Question> AllQuestions { get; set; }

        public MainViewModel()
        {
            _dbService = new DatabaseService();
            LoadAllQuestionsAsync();
        }

        public string SelectedEra
        {
            get => _selectedEra;
            set { _selectedEra = value; OnPropertyChanged(); }
        }

        public object CurrentContent
        {
            get => _currentContent;
            set { _currentContent = value; OnPropertyChanged(); }
        }

        public async void LoadAllQuestionsAsync()
        {
            var questions = new ObservableCollection<Question>();
            var eras = new[] { "ВКЛ", "ВОВ", "Послевоенное" };

            foreach (var era in eras)
            {
                // Используем QuestionService для получения вопросов
                var eraQuestions = await _dbService.Questions.GetQuestionsByEraShuffledAsync(era);
                foreach (var q in eraQuestions)
                {
                    questions.Add(q);
                }
            }

            AllQuestions = questions;
            OnPropertyChanged(nameof(AllQuestions));
        }

        public async void SelectEra(string era)
        {
            SelectedEra = era;
            // Используем QuestionService для получения вопросов
            var questions = await _dbService.Questions.GetQuestionsByEraShuffledAsync(era);
            int count = questions.Count;

            CurrentContent = new TextBlock
            {
                Text = $"Выбрана эпоха: {SelectedEra}\nВопросов: {count}\nНажмите 'Начать тест'",
                FontSize = 18,
                TextWrapping = System.Windows.TextWrapping.Wrap,
                Margin = new System.Windows.Thickness(20),
                TextAlignment = System.Windows.TextAlignment.Center
            };
        }

        public async void StartTest()
        {
            if (string.IsNullOrEmpty(SelectedEra))
            {
                CurrentContent = new TextBlock
                {
                    Text = "Сначала выберите эпоху!",
                    FontSize = 18,
                    Margin = new System.Windows.Thickness(20),
                    TextAlignment = System.Windows.TextAlignment.Center
                };
                return;
            }

            // Получаем перемешанные вопросы через QuestionService
            var eraQuestions = await _dbService.Questions.GetQuestionsByEraShuffledAsync(SelectedEra);
            var questionsObservable = new ObservableCollection<Question>(eraQuestions);
            var testView = new Views.TestView(questionsObservable, SelectedEra, _dbService);
            CurrentContent = testView;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}