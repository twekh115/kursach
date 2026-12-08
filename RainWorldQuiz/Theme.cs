using System.Drawing;

namespace RainWorldQuiz
{
    /// <summary>Общие цвета и константы стиля проекта (тёмно-оранжевый / светло-оранжевый).</summary>
    internal static class Theme
    {
        /// <summary>Тёмно-оранжевый — цвет заголовков/текста.</summary>
        public static readonly Color DarkOrange = Color.FromArgb(200, 90, 0);

        /// <summary>Светло-оранжевый — фон кнопок и формы (как у Button в проекте), растянут на всю форму.</summary>
        public static readonly Color LightOrange = Color.FromArgb(255, 215, 170);

        public const string FontName = "Segoe UI";
    }
}
