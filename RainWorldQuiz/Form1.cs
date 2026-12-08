using System.Windows.Forms;

namespace RainWorldQuiz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnStart_Click(object sender, System.EventArgs e)
        {
            StartQuiz();
        }

        private void TxtName_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter в поле имени = старт теста
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                StartQuiz();
            }
        }

        private void StartQuiz()
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя пользователя!", "Регистрация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            int userId;
            try
            {
                Db.EnsureDatabase();      // создаст таблицу Users, если её нет
                userId = Db.SaveUser(name); // сохраняем имя в БД, получаем Id
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить пользователя в базу данных:\n" + ex.Message +
                    "\n\nПроверьте строку подключения DbConnection в App.config.",
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            QuizResult.UserName = name;
            QuizResult.UserId = userId;
            QuizResult.CharacterId = -1;
            QuizResult.Finished = false;

            using (var f2 = new Form2())
            {
                f2.ShowDialog(this);
            }

            // После завершения теста показываем результат на главной форме
            if (QuizResult.Finished)
            {
                lblResult.Text = $"Ваш персонаж: {QuizResult.CharacterName}";
            }
            else
            {
                lblResult.Text = "";
            }
        }
    }
}
