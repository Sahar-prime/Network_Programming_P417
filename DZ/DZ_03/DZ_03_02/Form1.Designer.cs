using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DZ_03_02
{
    partial class Form1
    {
        private IContainer components = null;

        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label lblCount1;
        private NumericUpDown numericCount1;
        private Button btnStart1;
        private FlowLayoutPanel flowPanel1;
        private ProgressBar pbHorse1;
        private ProgressBar pbHorse2;
        private ProgressBar pbHorse3;
        private ProgressBar pbHorse4;
        private ProgressBar pbHorse5;
        private Button btnRace2;
        private ListBox listResults2;
        private Label lblLimit3;
        private TextBox txtLimit3;
        private Button btnCalc3;
        private ListBox listFib3;
        private TextBox txtFilePath4;
        private Button btnBrowse4;
        private TextBox txtWord4;
        private Button btnSearch4;
        private Label lblResult4;
        private TextBox txtDirPath5;
        private Button btnSelectDir5;
        private TextBox txtWord5;
        private Button btnSearch5;
        private TextBox txtReport5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();

            lblCount1 = new Label();
            numericCount1 = new NumericUpDown();
            btnStart1 = new Button();
            flowPanel1 = new FlowLayoutPanel();

            pbHorse1 = new ProgressBar();
            pbHorse2 = new ProgressBar();
            pbHorse3 = new ProgressBar();
            pbHorse4 = new ProgressBar();
            pbHorse5 = new ProgressBar();
            btnRace2 = new Button();
            listResults2 = new ListBox();

            lblLimit3 = new Label();
            txtLimit3 = new TextBox();
            btnCalc3 = new Button();
            listFib3 = new ListBox();

            txtFilePath4 = new TextBox();
            btnBrowse4 = new Button();
            txtWord4 = new TextBox();
            btnSearch4 = new Button();
            lblResult4 = new Label();

            txtDirPath5 = new TextBox();
            btnSelectDir5 = new Button();
            txtWord5 = new TextBox();
            btnSearch5 = new Button();
            txtReport5 = new TextBox();

            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            ((ISupportInitialize)(numericCount1)).BeginInit();
            this.SuspendLayout();

            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Size = new Size(760, 480);
            tabControlMain.Controls.AddRange(new Control[] { tabPage1, tabPage2, tabPage3, tabPage4, tabPage5 });

            tabPage1.Text = "1. Прогресс-бары";
            tabPage1.BackColor = SystemColors.Window;
            tabPage1.Controls.AddRange(new Control[] { lblCount1, numericCount1, btnStart1, flowPanel1 });

            lblCount1.Text = "Количество баров:";
            lblCount1.Location = new Point(15, 20);
            lblCount1.AutoSize = true;

            numericCount1.Location = new Point(145, 17);
            numericCount1.Size = new Size(70, 27);
            numericCount1.Minimum = 1;
            numericCount1.Maximum = 30;
            numericCount1.Value = 5;

            btnStart1.Text = "Старт";
            btnStart1.Location = new Point(230, 15);
            btnStart1.Size = new Size(100, 30);
            btnStart1.Click += btnStart1_Click;

            flowPanel1.Location = new Point(15, 55);
            flowPanel1.Size = new Size(715, 380);
            flowPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowPanel1.AutoScroll = true;
            flowPanel1.BorderStyle = BorderStyle.FixedSingle;

            tabPage2.Text = "2. Скачки";
            tabPage2.BackColor = SystemColors.Window;
            tabPage2.Controls.AddRange(new Control[] { pbHorse1, pbHorse2, pbHorse3, pbHorse4, pbHorse5, btnRace2, listResults2 });

            pbHorse1.Location = new Point(15, 20);
            pbHorse1.Size = new Size(440, 28);

            pbHorse2.Location = new Point(15, 60);
            pbHorse2.Size = new Size(440, 28);

            pbHorse3.Location = new Point(15, 100);
            pbHorse3.Size = new Size(440, 28);

            pbHorse4.Location = new Point(15, 140);
            pbHorse4.Size = new Size(440, 28);

            pbHorse5.Location = new Point(15, 180);
            pbHorse5.Size = new Size(440, 28);

            btnRace2.Text = "Старт гонки";
            btnRace2.Location = new Point(15, 225);
            btnRace2.Size = new Size(140, 35);
            btnRace2.Click += btnRace2_Click;

            listResults2.Location = new Point(475, 20);
            listResults2.Size = new Size(255, 240);
            listResults2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            tabPage3.Text = "3. Фибоначчи";
            tabPage3.BackColor = SystemColors.Window;
            tabPage3.Controls.AddRange(new Control[] { lblLimit3, txtLimit3, btnCalc3, listFib3 });

            lblLimit3.Text = "Верхняя граница:";
            lblLimit3.Location = new Point(15, 20);
            lblLimit3.AutoSize = true;

            txtLimit3.Location = new Point(140, 17);
            txtLimit3.Size = new Size(180, 27);
            txtLimit3.Text = "1000";

            btnCalc3.Text = "Рассчитать";
            btnCalc3.Location = new Point(335, 15);
            btnCalc3.Size = new Size(110, 30);
            btnCalc3.Click += btnCalc3_Click;

            listFib3.Location = new Point(15, 55);
            listFib3.Size = new Size(715, 380);
            listFib3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            tabPage4.Text = "4. Поиск в файле";
            tabPage4.BackColor = SystemColors.Window;
            tabPage4.Controls.AddRange(new Control[] { txtFilePath4, btnBrowse4, txtWord4, btnSearch4, lblResult4 });

            txtFilePath4.Location = new Point(15, 18);
            txtFilePath4.Size = new Size(500, 27);
            txtFilePath4.PlaceholderText = "Путь к файлу...";

            btnBrowse4.Text = "Обзор...";
            btnBrowse4.Location = new Point(525, 16);
            btnBrowse4.Size = new Size(100, 30);
            btnBrowse4.Click += btnBrowse4_Click;

            txtWord4.Location = new Point(15, 58);
            txtWord4.Size = new Size(300, 27);
            txtWord4.PlaceholderText = "Искомое слово...";

            btnSearch4.Text = "Найти в файле";
            btnSearch4.Location = new Point(330, 56);
            btnSearch4.Size = new Size(130, 30);
            btnSearch4.Click += btnSearch4_Click;

            lblResult4.Text = "Результат: ожидание запуска";
            lblResult4.Location = new Point(15, 105);
            lblResult4.AutoSize = true;
            lblResult4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            tabPage5.Text = "5. Поиск в папке";
            tabPage5.BackColor = SystemColors.Window;
            tabPage5.Controls.AddRange(new Control[] { txtDirPath5, btnSelectDir5, txtWord5, btnSearch5, txtReport5 });

            txtDirPath5.Location = new Point(15, 18);
            txtDirPath5.Size = new Size(500, 27);
            txtDirPath5.PlaceholderText = "Путь к директории...";

            btnSelectDir5.Text = "Папка...";
            btnSelectDir5.Location = new Point(525, 16);
            btnSelectDir5.Size = new Size(100, 30);
            btnSelectDir5.Click += btnSelectDir5_Click;

            txtWord5.Location = new Point(15, 58);
            txtWord5.Size = new Size(300, 27);
            txtWord5.PlaceholderText = "Искомое слово...";

            btnSearch5.Text = "Искать везде";
            btnSearch5.Location = new Point(330, 56);
            btnSearch5.Size = new Size(130, 30);
            btnSearch5.Click += btnSearch5_Click;

            txtReport5.Location = new Point(15, 100);
            txtReport5.Size = new Size(715, 335);
            txtReport5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtReport5.Multiline = true;
            txtReport5.ScrollBars = ScrollBars.Vertical;
            txtReport5.ReadOnly = true;

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(760, 480);
            this.Controls.Add(tabControlMain);
            this.Text = "Домашнее задание — Многопоточность и асинхронность";
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((ISupportInitialize)(numericCount1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}