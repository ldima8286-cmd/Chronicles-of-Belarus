using System;
using System.Linq;
using System.Windows;
using BelarusChronicles.Models;
using BelarusChronicles.Services;

namespace BelarusChronicles.Views
{
    public partial class QuestionManager : Window
    {
        private readonly DatabaseService _dbService;

        public QuestionManager(DatabaseService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            LoadData();
        }

        private async void LoadData()
        {
            var eras = await _dbService.Questions.GetAllErasAsync();
            EraFilter.Items.Clear();
            EraFilter.Items.Add("Все");
            foreach (var era in eras)
            {
                EraFilter.Items.Add(era);
            }
            EraFilter.SelectedIndex = 0;

            await LoadQuestions();
        }

        private async Task LoadQuestions()
        {
            var selectedEra = EraFilter.SelectedItem?.ToString();
            var allQuestions = await _dbService.Questions.GetAllQuestionsAsync();

            var filtered = selectedEra == "Все" || string.IsNullOrEmpty(selectedEra)
                ? allQuestions
                : allQuestions.Where(q => q.Era == selectedEra).ToList();

            QuestionsGrid.ItemsSource = filtered;
            TotalCount.Text = filtered.Count.ToString();
        }

        private async void EraFilter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            await LoadQuestions();
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new QuestionDialog(_dbService);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                await LoadQuestions();
            }
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (QuestionsGrid.SelectedItem is Question selected)
            {
                var dialog = new QuestionDialog(_dbService, selected);
                dialog.Owner = this;
                if (dialog.ShowDialog() == true)
                {
                    await LoadQuestions();
                }
            }
            else
            {
                MessageBox.Show("Выберите вопрос для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (QuestionsGrid.SelectedItem is Question selected)
            {
                var result = MessageBox.Show($"Удалить вопрос: {selected.Text}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _dbService.Questions.DeleteQuestionAsync(selected.Id);
                    await LoadQuestions();
                }
            }
            else
            {
                MessageBox.Show("Выберите вопрос для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadQuestions();
        }
    }
}