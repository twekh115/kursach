namespace RainWorldQuiz
{
    /// <summary>
    /// Хранилище результата теста (пробрасывается из Form2 в Form1 при возврате).
    /// </summary>
    internal static class QuizResult
    {
        public static string UserName = "";
        public static int UserId;              // Id пользователя в таблице Users
        public static int CharacterId = -1;    // 0..5 — индекс персонажа
        public static bool Finished = false;   // тест пройден до конца?

        public static string CharacterName =>
            (CharacterId >= 0 && CharacterId < QuizData.Characters.Length)
                ? QuizData.Characters[CharacterId]
                : "—";
    }
}
