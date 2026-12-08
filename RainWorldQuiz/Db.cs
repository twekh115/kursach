using System;
using System.Configuration;
using System.IO;
using Microsoft.Data.Sqlite;

namespace RainWorldQuiz
{
    /// <summary>
    /// Простой доступ к локальной базе SQLite (Microsoft.Data.Sqlite).
    /// Файл базы RainWorldQuiz.db создаётся автоматически рядом с .exe
    /// при первом запуске программы.
    /// Строку подключения можно переопределить в App.config (appSettings: "DbConnection").
    /// </summary>
    internal static class Db
    {
        /// <summary>Полный путь к файлу базы RainWorldQuiz.db (рядом с исполняемым файлом).</summary>
        public static string DatabasePath
        {
            get
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory; // папка, где лежит .exe
                return Path.Combine(dir, "RainWorldQuiz.db");
            }
        }

        public static string ConnectionString
        {
            get
            {
                try
                {
                    string s = ConfigurationManager.AppSettings["DbConnection"];
                    if (!string.IsNullOrWhiteSpace(s)) return s;
                }
                catch { /* если App.config отсутствует — берём дефолт */ }

                // По умолчанию — файл RainWorldQuiz.db рядом с .exe
                return new SqliteConnectionStringBuilder
                {
                    DataSource = DatabasePath,
                    Mode = SqliteOpenMode.ReadWriteCreate   // файл создастся сам, если его нет
                }.ToString();
            }
        }

        /// <summary>Создаёт таблицу Users, если её ещё нет. Безопасно вызывать многократно.</summary>
        public static void EnsureDatabase()
        {
            const string sql = @"
CREATE TABLE IF NOT EXISTS Users
(
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL,
    CharacterId INTEGER NULL,
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
);";

            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Сохраняет имя пользователя, возвращает Id новой записи.</summary>
        public static int SaveUser(string name)
        {
            const string sql = @"INSERT INTO Users (Name) VALUES ($Name); SELECT last_insert_rowid();";

            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("$Name", name);
                conn.Open();
                object res = cmd.ExecuteScalar();
                return Convert.ToInt32(res);
            }
        }

        /// <summary>Записывает итогового персонажа теста в строку пользователя.</summary>
        public static void UpdateUserCharacter(int userId, int characterId)
        {
            const string sql = @"UPDATE Users SET CharacterId = $CharacterId WHERE Id = $Id;";

            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("$CharacterId", characterId);
                cmd.Parameters.AddWithValue("$Id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
