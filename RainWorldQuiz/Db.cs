using System.Configuration;
using Microsoft.Data.SqlClient;

namespace RainWorldQuiz
{
    /// <summary>
    /// Простой доступ к БД MS SQL Server.
    /// Строка подключения берётся из App.config (appSettings: "DbConnection"),
    /// если её нет — используется значение по умолчанию для LocalDB.
    /// </summary>
    internal static class Db
    {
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

                return @"Server=(localdb)\MSSQLLocalDB;Database=RainWorldQuizDb;Trusted_Connection=True;";
            }
        }

        /// <summary>Создаёт таблицы, если их ещё нет. Безопасно вызывать многократно.</summary>
        public static void EnsureDatabase()
        {
            const string sql = @"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    CharacterId INT           NULL,
    CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Сохраняет имя пользователя, возвращает Id новой записи.</summary>
        public static int SaveUser(string name)
        {
            const string sql = @"INSERT INTO dbo.Users (Name) OUTPUT INSERTED.Id VALUES (@Name);";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                conn.Open();
                object res = cmd.ExecuteScalar();
                return Convert.ToInt32(res);
            }
        }

        /// <summary>Записывает итогового персонажа теста в строку пользователя.</summary>
        public static void UpdateUserCharacter(int userId, int characterId)
        {
            const string sql = @"UPDATE dbo.Users SET CharacterId = @CharacterId WHERE Id = @Id;";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@CharacterId", SqlDbType.Int).Value = characterId;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
