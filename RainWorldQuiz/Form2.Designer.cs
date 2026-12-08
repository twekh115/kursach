using System.Drawing;
using System.Windows.Forms;

namespace RainWorldQuiz
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblQuestion;
        private RadioButton[] rbAnswers;   // создаются в коде (4 варианта)
        private Button btnNext;            // правый нижний угол: смена вопроса + сохранение балла
        private Label lblProgress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblQuestion = new Label();
            this.btnNext = new Button();
            this.lblProgress = new Label();
            this.SuspendLayout();

            //
            // lblQuestion — текст вопроса
            //
            this.lblQuestion.AutoSize = false;
            this.lblQuestion.ForeColor = Theme.DarkOrange;
            this.lblQuestion.Font = new Font(Theme.FontName, 15F, FontStyle.Bold);
            this.lblQuestion.Location = new Point(30, 30);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new Size(620, 70);
            this.lblQuestion.TextAlign = ContentAlignment.MiddleLeft;

            //
            // btnNext — кнопка в правом нижнем углу
            //
            this.btnNext.FlatStyle = FlatStyle.Flat;
            this.btnNext.FlatAppearance.BorderColor = Theme.DarkOrange;
            this.btnNext.FlatAppearance.BorderSize = 2;
            this.btnNext.BackColor = Theme.LightOrange;
            this.btnNext.ForeColor = Theme.DarkOrange;
            this.btnNext.Font = new Font(Theme.FontName, 11F, FontStyle.Bold);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(170, 45);
            this.btnNext.Text = "ДАЛЕЕ ▶";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.TabStop = false;
            this.btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnNext.Click += new EventHandler(this.BtnNext_Click);

            //
            // lblProgress — счётчик вопроса (без баллов!)
            //
            this.lblProgress.AutoSize = true;
            this.lblProgress.ForeColor = Theme.DarkOrange;
            this.lblProgress.Font = new Font(Theme.FontName, 9F, FontStyle.Regular);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Location = new Point(20, 381); // позиция уточняется в Form2_Load под размер формы
            this.lblProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            //
            // Form2
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Theme.LightOrange;   // фон как у кнопки, растянут до краёв
            this.ClientSize = new Size(684, 411);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.btnNext);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Name = "Form2";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Тест";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
