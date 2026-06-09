using System.Windows;
using System.Windows.Controls;
using BelarusChronicles.Services;

namespace BelarusChronicles.Views
{
    public partial class MainWindow : Window
    {
        private ViewModels.MainViewModel _vm;
        private DatabaseService _db; // Добавляем поле для базы данных

        public MainWindow()
        {
            InitializeComponent();
            _db = new DatabaseService(); // Инициализируем БД
            _vm = new ViewModels.MainViewModel();
            DataContext = _vm;
        }

        private void Era_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            _vm.SelectEra(btn.Tag.ToString());
            MainContent.Content = _vm.CurrentContent;
        }

        private void StartTest_Click(object sender, RoutedEventArgs e)
        {
            _vm.StartTest();
            MainContent.Content = _vm.CurrentContent;
        }

        private void ManageQuestions_Click(object sender, RoutedEventArgs e)
        {
            var manager = new QuestionManager(_db);
            manager.Owner = this;
            manager.ShowDialog();
        }
    }
}