using System.Drawing;
using System.Windows.Forms;

namespace RainWorldQuiz
{
    public partial class Form2 : Form
    {
        private int currentQuestion = 0;          // индекс текущего вопроса
        private readonly int[] scores = new int[6]; // баллы персонажей (пользователю не показываются)
        private readonly Random rng = new Random();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Создаём 4 радиокнопки для вариантов ответа
            rbAnswers = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                rbAnswers[i] = new RadioButton
                {
                    Name = "rbAnswer" + i,
                    Location = new Point(50, 120 + i * 50),
                    Size = new Size(580, 40),
                    Font = new Font(Theme.FontName, 11F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(60, 30, 0),
                    BackColor = Theme.LightOrange,
                    FlatStyle = FlatStyle.Flat,
                    TabStop = true
                };
                Controls.Add(rbAnswers[i]);
            }

            // Кнопка — строго в правом нижнем углу
            btnNext.Location = new Point(
                ClientSize.Width - btnNext.Width - 20,
                ClientSize.Height - btnNext.Height - 15);
            lblProgress.Location = new Point(20, ClientSize.Height - 30);

            ShowQuestion();
        }

        private void ShowQuestion()
        {
            var q = QuizData.Questions[currentQuestion];
            lblQuestion.Text = q.Text;

            for (int i = 0; i < 4; i++)
            {
                rbAnswers[i].Text = q.Answers[i];
                rbAnswers[i].Checked = false;
            }

            lblProgress.Text = $"Вопрос {currentQuestion + 1} из {QuizData.Questions.Length}";
            btnNext.Text = (currentQuestion == QuizData.Questions.Length - 1)
                ? "ЗАВЕРШИТЬ ✔"
                : "ДАЛЕЕ ▶";
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            // Найти выбранный вариант
            int selected = -1;
            for (int i = 0; i < 4; i++)
            {
                if (rbAnswers[i].Checked) { selected = i; break; }
            }

            if (selected == -1)
            {
                MessageBox.Show("Выберите один из вариантов ответа!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Сохраняем балл за предыдущий ответ: +1 персонажу, к которому привязан вариант
            scores[QuizData.Questions[currentQuestion].PointsTo[selected]]++;

            if (currentQuestion < QuizData.Questions.Length - 1)
            {
                // Сменяем вопрос
                currentQuestion++;
                ShowQuestion();
            }
            else
            {
                FinishTest();
            }
        }

        private void FinishTest()
        {
            // Подсчёт: ищем максимум
            int best = 0;
            for (int i = 1; i < scores.Length; i++)
            {
                if (scores[i] > scores[best]) best = i;
            }

            // Если на двух (или более) персонажах баллы одинаковые —
            // +1 балл добавляется случайному из лидирующих (команда случайности)
            var leaders = new List<int>();
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] == scores[best]) leaders.Add(i);
            }

            int winner;
            if (leaders.Count > 1)
            {
                winner = leaders[rng.Next(leaders.Count)]; // случайный выбор среди равных
                scores[winner]++;                          // +1 балл выбранному рандомно
            }
            else
            {
                winner = best;
            }

            // Сохраняем итогового персонажа в БД в строку пользователя
            try
            {
                Db.UpdateUserCharacter(QuizResult.UserId, winner);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Персонаж определён, но не удалось сохранить его в базу данных:\n" + ex.Message,
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            QuizResult.CharacterId = winner;
            QuizResult.Finished = true;

            MessageBox.Show(
                $"{QuizResult.UserName}, ваш персонаж — «{QuizResult.CharacterName}»!",
                "Результат теста", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close(); // возврат в Form1, где результат отобразится на титуле
        }
    }
}
