using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using BelarusChronicles.Models;

namespace BelarusChronicles.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        public QuestionService Questions { get; private set; }

        public DatabaseService()
        {
            var databasePath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BelarusChronicles",
                "questions.db"
            );

            var directory = System.IO.Path.GetDirectoryName(databasePath);
            if (!System.IO.Directory.Exists(directory))
                System.IO.Directory.CreateDirectory(directory!);

            _connectionString = $"Data Source={databasePath}";
            Questions = new QuestionService(_connectionString);
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Проверяем и обновляем схему
            var checkColumnsCommand = new SqliteCommand(
                "PRAGMA table_info(Questions)",
                connection);

            using var reader = checkColumnsCommand.ExecuteReader();
            bool hasOptionsText = false;

            while (reader.Read())
            {
                var columnName = reader.GetString(1);
                if (columnName == "OptionsText")
                {
                    hasOptionsText = true;
                    break;
                }
            }

            // Если нет колонки OptionsText, удаляем старую таблицу и создаем новую
            if (!hasOptionsText)
            {
                var dropTableCommand = new SqliteCommand("DROP TABLE IF EXISTS Questions", connection);
                dropTableCommand.ExecuteNonQuery();

                var dropResultsCommand = new SqliteCommand("DROP TABLE IF EXISTS TestResults", connection);
                dropResultsCommand.ExecuteNonQuery();
            }

            // Создание таблицы
            var createTables = @"
        CREATE TABLE IF NOT EXISTS Questions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Text TEXT NOT NULL,
            OptionsText TEXT NOT NULL,
            CorrectAnswerIndex INTEGER NOT NULL,
            Explanation TEXT NOT NULL,
            Era TEXT NOT NULL
        );
        
        CREATE TABLE IF NOT EXISTS TestResults (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Era TEXT NOT NULL,
            Score INTEGER NOT NULL,
            TotalQuestions INTEGER NOT NULL,
            Percentage INTEGER NOT NULL,
            CompletedAt TEXT NOT NULL,
            Mistakes TEXT NOT NULL
        );
    ";

            using var command = new SqliteCommand(createTables, connection);
            command.ExecuteNonQuery();

            // Проверяем, есть ли вопросы
            var checkCommand = new SqliteCommand("SELECT COUNT(*) FROM Questions", connection);
            var count = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (count == 0)
            {
                SeedQuestions(connection);
            }
        }

        private void SeedQuestions(SqliteConnection connection)
        {
            var questions = GetDefaultQuestions();

            foreach (var q in questions)
            {
                var insertCommand = new SqliteCommand(
                    @"INSERT INTO Questions (Text, OptionsText, CorrectAnswerIndex, Explanation, Era) 
                      VALUES (@Text, @OptionsText, @CorrectAnswerIndex, @Explanation, @Era)",
                    connection);

                insertCommand.Parameters.AddWithValue("@Text", q.Text);
                insertCommand.Parameters.AddWithValue("@OptionsText", q.OptionsText);
                insertCommand.Parameters.AddWithValue("@CorrectAnswerIndex", q.CorrectAnswerIndex);
                insertCommand.Parameters.AddWithValue("@Explanation", q.Explanation);
                insertCommand.Parameters.AddWithValue("@Era", q.Era);

                insertCommand.ExecuteNonQuery();
            }
        }

        private List<Question> GetDefaultQuestions()
        {
            var questions = new List<Question>();

            // ВКЛ вопросы
            var vklQuestions = new[]
            {
                new { Text = "Когда образовалось Великое княжество Литовское?", Options = new[] { "XIII век", "XIV век", "XII век", "XI век" }, Correct = 0, Explanation = "В XIII веке при князе Миндовге." },
                new { Text = "Какая первая столица ВКЛ?", Options = new[] { "Вильно", "Новогрудок", "Полоцк", "Киев" }, Correct = 1, Explanation = "Новогрудок был первой столицей." },
                new { Text = "Как назывался свод законов ВКЛ 1588 года?", Options = new[] { "Русская Правда", "Статут ВКЛ", "Судебник", "Литовская метрика" }, Correct = 1, Explanation = "Третий Статут ВКЛ." },
                new { Text = "Кто подписал Кревскую унию?", Options = new[] { "Витовт", "Ягайло", "Миндовг", "Гедимин" }, Correct = 1, Explanation = "Ягайло подписал унию в 1385 году." },
                new { Text = "Год Грюнвальдской битвы?", Options = new[] { "1409", "1410", "1411", "1412" }, Correct = 1, Explanation = "15 июля 1410 года." },
                new { Text = "Кто основал Вильно?", Options = new[] { "Миндовг", "Гедимин", "Ольгерд", "Кейстут" }, Correct = 1, Explanation = "Гедимин перенёс столицу в Вильно." },
                new { Text = "Официальный язык ВКЛ?", Options = new[] { "Латынь", "Старобелорусский", "Польский", "Немецкий" }, Correct = 1, Explanation = "Старобелорусский язык." },
                new { Text = "Год Люблинской унии?", Options = new[] { "1559", "1569", "1579", "1589" }, Correct = 1, Explanation = "Образование Речи Посполитой." },
                new { Text = "Статут ВКЛ 1529 года - это?", Options = new[] { "Первый", "Второй", "Третий", "Четвертый" }, Correct = 0, Explanation = "Первый Статут ВКЛ." }
            };

            foreach (var q in vklQuestions)
            {
                var question = new Question
                {
                    Text = q.Text,
                    Options = q.Options.ToList(),
                    CorrectAnswerIndex = q.Correct,
                    Explanation = q.Explanation,
                    Era = "ВКЛ"
                };
                questions.Add(question);
            }

            // ВОВ вопросы
            var ww2Questions = new[]
            {
                new { Text = "Когда началась Великая Отечественная война?", Options = new[] { "1 сентября 1939", "22 июня 1941", "7 ноября 1941", "9 мая 1945" }, Correct = 1, Explanation = "22 июня 1941 года." },
                new { Text = "Операция по освобождению Беларуси?", Options = new[] { "Цитадель", "Багратион", "Тайфун", "Кутузов" }, Correct = 1, Explanation = "Операция 'Багратион'." },
                new { Text = "Сколько длилась оборона Брестской крепости?", Options = new[] { "Неделю", "Около месяца", "3 месяца", "Полгода" }, Correct = 1, Explanation = "Около месяца." },
                new { Text = "Когда освободили Минск?", Options = new[] { "22 июня 1944", "3 июля 1944", "1 июля 1944", "10 июля 1944" }, Correct = 1, Explanation = "3 июля 1944 года." },
                new { Text = "Кто командовал операцией 'Багратион'?", Options = new[] { "Жуков", "Рокоссовский", "Конев", "Василевский" }, Correct = 1, Explanation = "Константин Рокоссовский." },
                new { Text = "Руководитель партизан в Беларуси?", Options = new[] { "Пономаренко", "Батов", "Рокоссовский", "Черняховский" }, Correct = 0, Explanation = "Пантелеймон Пономаренко." },
                new { Text = "День независимости Беларуси?", Options = new[] { "22 июня", "3 июля", "9 мая", "7 ноября" }, Correct = 1, Explanation = "3 июля - день освобождения Минска." }
            };

            foreach (var q in ww2Questions)
            {
                var question = new Question
                {
                    Text = q.Text,
                    Options = q.Options.ToList(),
                    CorrectAnswerIndex = q.Correct,
                    Explanation = q.Explanation,
                    Era = "ВОВ"
                };
                questions.Add(question);
            }

            return questions;
        }

        public async Task<int> SaveTestResultAsync(TestResult result)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Сначала вставляем данные
            var insertCommand = new SqliteCommand(
                @"INSERT INTO TestResults (Era, Score, TotalQuestions, Percentage, CompletedAt, Mistakes) 
          VALUES (@Era, @Score, @TotalQuestions, @Percentage, @CompletedAt, @Mistakes)",
                connection);

            insertCommand.Parameters.AddWithValue("@Era", result.Era);
            insertCommand.Parameters.AddWithValue("@Score", result.Score);
            insertCommand.Parameters.AddWithValue("@TotalQuestions", result.TotalQuestions);
            insertCommand.Parameters.AddWithValue("@Percentage", result.Percentage);
            insertCommand.Parameters.AddWithValue("@CompletedAt", result.CompletedAt.ToString("o"));
            insertCommand.Parameters.AddWithValue("@Mistakes", result.Mistakes);

            await insertCommand.ExecuteNonQueryAsync();

            // Потом получаем последний ID
            var idCommand = new SqliteCommand("SELECT last_insert_rowid()", connection);
            var id = await idCommand.ExecuteScalarAsync();

            return Convert.ToInt32(id);
        }

        public async Task<List<TestResult>> GetTestResultsAsync(string? era = null)
        {
            var results = new List<TestResult>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            string query = string.IsNullOrEmpty(era)
                ? "SELECT * FROM TestResults ORDER BY CompletedAt DESC"
                : "SELECT * FROM TestResults WHERE Era = @Era ORDER BY CompletedAt DESC";

            var command = new SqliteCommand(query, connection);
            if (!string.IsNullOrEmpty(era))
                command.Parameters.AddWithValue("@Era", era);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var result = new TestResult
                {
                    Id = reader.GetInt32(0),
                    Era = reader.GetString(1),
                    Score = reader.GetInt32(2),
                    TotalQuestions = reader.GetInt32(3),
                    Percentage = reader.GetInt32(4),
                    CompletedAt = DateTime.Parse(reader.GetString(5)),
                    Mistakes = reader.GetString(6)
                };
                results.Add(result);
            }

            return results;
        }
    }
}