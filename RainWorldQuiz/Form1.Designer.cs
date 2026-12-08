using System.Drawing;
using System.Windows.Forms;

namespace RainWorldQuiz
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private TextBox txtName;
        private Button btnStart;
        private Panel pnlHeader;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.txtName = new TextBox();
            this.btnStart = new Button();
            this.lblResult = new Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            //
            // lblTitle — заголовок "РЕГИСТРАЦИЯ" тёмно-оранжевым,
            // на светло-оранжевой плашке (как у кнопки), привязанной к TextBox
            //
            this.lblTitle.AutoSize = false;
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Height = 64;
            this.lblTitle.Text = "РЕГИСТРАЦИЯ";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = Theme.DarkOrange;
            this.lblTitle.BackColor = Color.Transparent;
            this.lblTitle.Font = new Font(Theme.FontName, 24F, FontStyle.Bold);

            //
            // pnlHeader — светло-оранжевый фон под заголовком,
            // визуально "прикреплён" к TextBox стрелкой-переходом
            //
            // Плашка чуть темнее фона формы, чтобы заголовок был виден на светло-оранжевом фоне
            this.pnlHeader.BackColor = Color.FromArgb(255, 190, 120);
            // lblTitle добавляем ПОСЛЕ задания размера панели — иначе Dock=Top
            // схлопнет её высоту до высоты лейбла (баг с авто-раскладкой)
            this.pnlHeader.Location = new Point(150, 40);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(380, 64);
            this.pnlHeader.TabIndex = 0;

            //
            // txtName — поле "ВВЕДИТЕ ИМЯ ПОЛЬЗОВАТЕЛЯ"
            //
            this.txtName.Font = new Font(Theme.FontName, 12F, FontStyle.Regular);
            this.txtName.BorderStyle = BorderStyle.FixedSingle;
            this.txtName.Location = new Point(190, 150);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(300, 30);
            this.txtName.TabIndex = 1;
            this.txtName.KeyDown += new KeyEventHandler(this.TxtName_KeyDown);

            //
            // btnStart — кнопка старта теста (светло-оранжевая, как в проекте)
            //
            this.btnStart.FlatStyle = FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderColor = Theme.DarkOrange;
            this.btnStart.FlatAppearance.BorderSize = 2;
            this.btnStart.BackColor = Theme.LightOrange;
            this.btnStart.ForeColor = Theme.DarkOrange;
            this.btnStart.Font = new Font(Theme.FontName, 12F, FontStyle.Bold);
            this.btnStart.Location = new Point(265, 210);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new Size(150, 45);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "НАЧАТЬ ТЕСТ";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new EventHandler(this.BtnStart_Click);

            //
            // lblResult — сюда выводим итог после возврата из Form2
            //
            this.lblResult.AutoSize = true;
            this.lblResult.ForeColor = Theme.DarkOrange;
            this.lblResult.Font = new Font(Theme.FontName, 13F, FontStyle.Bold);
            this.lblResult.Location = new Point(150, 290);
            this.lblResult.Name = "lblResult";
            this.lblResult.Text = "";

            //
            // Form1
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Theme.LightOrange;   // фон формы — тот же, что у кнопки, растянут до краёв
            this.ClientSize = new Size(684, 411);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtName);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Регистрация";
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
