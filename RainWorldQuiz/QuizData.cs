namespace RainWorldQuiz
{
    /// <summary>
    /// Данные теста: 6 персонажей, 5 вопросов по 4 варианта.
    /// Вариант хранит индекс персонажа (0..5), которому даёт 1 балл.
    /// </summary>
    internal static class QuizData
    {
        // Индексы персонажей: 0-Выживший, 1-Монк, 2-Охотник, 3-Арти, 4-Мастер копья, 5-Саинт
        public static readonly string[] Characters =
        {
            "Выживший",
            "Монк",
            "Охотник",
            "Арти",
            "Мастер копья",
            "Саинт"
        };

        public struct Question
        {
            public string Text;
            public string[] Answers;
            public int[] PointsTo; // кому из персонажей идёт +1 балл за вариант

            public Question(string text, string[] answers, int[] pointsTo)
            {
                Text = text;
                Answers = answers;
                PointsTo = pointsTo;
            }
        }

        public static readonly Question[] Questions =
        {
            new Question(
                "1. Откуда вы узнали про игру Rain World?",
                new[] { "Отсюда", "Неотсюда", "От друга", "Случайно" },
                new[] { 0, 3, 1, 4 }),          // +1 Выживший, +4 Арти, +2 Охотник, +5 Мастер копья

            new Question(
                "2. Мораль —",
                new[] { "Субъективна", "Объективна", "Материальна", "Отрицательна" },
                new[] { 2, 3, 5, 0 }),          // +3 Охотник, +4 Арти, +6 Саинт, +1 Выживший

            new Question(
                "3. Вы нажали бы на кнопку:",
                new[] { "Красную (выживут все)", "Синюю (выживут только если на неё нажмут более 50%)", "Криней", "????" },
                new[] { 2, 1, 5, 3 }),          // +3, +2, +6, +4

            new Question(
                "4. Ten feet twenty —",
                new[] { "the Flower Man", "kys", "I miss that kind of misery", "Is waiting for the touch of his hand" },
                new[] { 4, 3, 5, 0 }),          // +5, +4, +6, +1

            new Question(
                "5. Во всём виноват:",
                new[] { "Америка", "Евреи", "Гос. долг США", "Тупая фрута" },
                new[] { 2, 4, 0, 3 }),          // +3, +5, +1, +4
        };
    }
}
