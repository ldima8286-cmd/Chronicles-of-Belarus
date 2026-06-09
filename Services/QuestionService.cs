using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BelarusChronicles.Models;

namespace BelarusChronicles.Services
{
    public class QuestionService
    {
        private readonly string _connectionString;

        public QuestionService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Question>> GetQuestionsByEraShuffledAsync(string era)
        {
            var questions = new List<Question>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // ORDER BY RANDOM() для SQLite - перемешивание
            var command = new SqliteCommand(
                "SELECT * FROM Questions WHERE Era = @Era ORDER BY RANDOM()",
                connection);
            command.Parameters.AddWithValue("@Era", era);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                questions.Add(MapToQuestion(reader));
            }

            return questions;
        }

        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            var questions = new List<Question>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT * FROM Questions ORDER BY Id", connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                questions.Add(MapToQuestion(reader));
            }

            return questions;
        }

        // Самый простой и надежный способ для SQLite
        public async Task<int> AddQuestionAsync(Question question)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            // Сначала вставляем
            var insertCommand = new SqliteCommand(
                @"INSERT INTO Questions (Text, OptionsText, CorrectAnswerIndex, Explanation, Era) 
          VALUES (@Text, @OptionsText, @CorrectAnswerIndex, @Explanation, @Era)",
                connection);

            insertCommand.Parameters.AddWithValue("@Text", question.Text);
            insertCommand.Parameters.AddWithValue("@OptionsText", question.OptionsText);
            insertCommand.Parameters.AddWithValue("@CorrectAnswerIndex", question.CorrectAnswerIndex);
            insertCommand.Parameters.AddWithValue("@Explanation", question.Explanation);
            insertCommand.Parameters.AddWithValue("@Era", question.Era);

            await insertCommand.ExecuteNonQueryAsync();

            // Потом получаем последний ID
            var idCommand = new SqliteCommand("SELECT last_insert_rowid()", connection);
            var id = await idCommand.ExecuteScalarAsync();

            return Convert.ToInt32(id);
        }

        public async Task<bool> SaveTestResultAsync(TestResult result)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqliteCommand(
                @"INSERT INTO TestResults (Era, Score, TotalQuestions, Percentage, CompletedAt, Mistakes) 
          VALUES (@Era, @Score, @TotalQuestions, @Percentage, @CompletedAt, @Mistakes)",
                connection);

            command.Parameters.AddWithValue("@Era", result.Era);
            command.Parameters.AddWithValue("@Score", result.Score);
            command.Parameters.AddWithValue("@TotalQuestions", result.TotalQuestions);
            command.Parameters.AddWithValue("@Percentage", result.Percentage);
            command.Parameters.AddWithValue("@CompletedAt", result.CompletedAt.ToString("o"));
            command.Parameters.AddWithValue("@Mistakes", result.Mistakes);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> UpdateQuestionAsync(Question question)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqliteCommand(
                @"UPDATE Questions 
                  SET Text = @Text, 
                      OptionsText = @OptionsText, 
                      CorrectAnswerIndex = @CorrectAnswerIndex, 
                      Explanation = @Explanation, 
                      Era = @Era 
                  WHERE Id = @Id",
                connection);

            command.Parameters.AddWithValue("@Id", question.Id);
            command.Parameters.AddWithValue("@Text", question.Text);
            command.Parameters.AddWithValue("@OptionsText", question.OptionsText);
            command.Parameters.AddWithValue("@CorrectAnswerIndex", question.CorrectAnswerIndex);
            command.Parameters.AddWithValue("@Explanation", question.Explanation);
            command.Parameters.AddWithValue("@Era", question.Era);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqliteCommand("DELETE FROM Questions WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<List<string>> GetAllErasAsync()
        {
            var eras = new List<string>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqliteCommand("SELECT DISTINCT Era FROM Questions ORDER BY Era", connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                eras.Add(reader.GetString(0));
            }

            return eras;
        }

        private Question MapToQuestion(SqliteDataReader reader)
        {
            return new Question
            {
                Id = reader.GetInt32(0),
                Text = reader.GetString(1),
                OptionsText = reader.GetString(2),
                CorrectAnswerIndex = reader.GetInt32(3),
                Explanation = reader.GetString(4),
                Era = reader.GetString(5)
            };
        }
    }
}