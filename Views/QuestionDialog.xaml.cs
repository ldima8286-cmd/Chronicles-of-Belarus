using BelarusChronicles.Models;
using BelarusChronicles.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BelarusChronicles.Views
{
    public partial class QuestionDialog : Window
    {
        private readonly DatabaseService _dbService;
        private readonly Question _editingQuestion;

        public QuestionDialog(DatabaseService dbService, Question question = null)
        {
            InitializeComponent();
            _dbService = dbService;
            _editingQuestion = question;

            // Подписываем события
            SaveButton.Click += SaveButton_Click;
            CancelButton.Click += CancelButton_Click;

            if (question != null)
            {
                Title = "Редактирование вопроса";
                LoadQuestion(question);
            }
        }

        private void LoadQuestion(Question question)
        {
            TextTextBox.Text = question.Text;

            for (int i = 0; i < question.Options.Count && i < 4; i++)
            {
                var textBox = GetOptionTextBox(i);
                if (textBox != null)
                    textBox.Text = question.Options[i];
            }

            ExplanationTextBox.Text = question.Explanation;

            // Выбираем эпоху
            foreach (ComboBoxItem item in EraCombo.Items)
            {
                if (item.Content.ToString() == question.Era)
                {
                    EraCombo.SelectedItem = item;
                    break;
                }
            }
        }

        private TextBox GetOptionTextBox(int index)
        {
            return index switch
            {
                0 => Option1,
                1 => Option2,
                2 => Option3,
                3 => Option4,
                _ => null
            };
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения
            if (string.IsNullOrWhiteSpace(TextTextBox.Text))
            {
                MessageBox.Show("Введите вопрос", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var options = new[]
            {
                Option1.Text, Option2.Text, Option3.Text, Option4.Text
            }.Where(o => !string.IsNullOrWhiteSpace(o)).ToList();

            if (options.Count < 2)
            {
                MessageBox.Show("Введите минимум 2 варианта ответа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var era = (EraCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ВКЛ";

            var question = _editingQuestion ?? new Question();
            question.Text = TextTextBox.Text;
            question.Options = options;
            question.CorrectAnswerIndex = 0; // По умолчанию первый вариант
            question.Explanation = ExplanationTextBox.Text;
            question.Era = era;

            bool success;
            if (_editingQuestion == null)
            {
                var id = await _dbService.Questions.AddQuestionAsync(question);
                success = id > 0; // Преобразуем int в bool
            }
            else
            {
                success = await _dbService.Questions.UpdateQuestionAsync(question);
            }

            if (success)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении вопроса", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}