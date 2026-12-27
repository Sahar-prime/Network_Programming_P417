using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace DZ_03_02
{
    public partial class Form1 : Form
    {
        private readonly Random rnd = new Random();
        private readonly List<string> raceResults = new List<string>();
        private readonly object raceLock = new object();

        public Form1()
        {
            InitializeComponent();
        }

        // ЗАДАНИЕ 1
        private void btnStart1_Click(object sender, EventArgs e)
        {
            flowPanel1.Controls.Clear();
            int count = (int)numericCount1.Value;

            for (int i = 0; i < count; i++)
            {
                Color randomColor;
                lock (rnd)
                {
                    randomColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                }

                ColoredProgressBar pb = new ColoredProgressBar
                {
                    Width = flowPanel1.Width - 30,
                    Height = 25,
                    Maximum = 100,
                    BarColor = randomColor
                };

                flowPanel1.Controls.Add(pb);

                Thread thread = new Thread(() => AnimateBar(pb))
                {
                    IsBackground = true
                };
                thread.Start();
            }
        }

        private void AnimateBar(ProgressBar pb)
        {
            while (!pb.IsDisposed && pb.Value < pb.Maximum)
            {
                int step, delay;
                lock (rnd)
                {
                    step = rnd.Next(1, 6);
                    delay = rnd.Next(40, 180);
                }

                try
                {
                    pb.Invoke((MethodInvoker)(() =>
                    {
                        pb.Value = Math.Min(pb.Maximum, pb.Value + step);
                    }));
                }
                catch { break; }

                Thread.Sleep(delay);
            }
        }

        // ЗАДАНИЕ 2
        private void btnRace2_Click(object sender, EventArgs e)
        {
            btnRace2.Enabled = false;
            listResults2.Items.Clear();
            raceResults.Clear();

            ProgressBar[] horses = { pbHorse1, pbHorse2, pbHorse3, pbHorse4, pbHorse5 };

            for (int i = 0; i < horses.Length; i++)
            {
                horses[i].Value = 0;
                int horseNumber = i + 1;
                ProgressBar currentPb = horses[i];

                Thread t = new Thread(() => RunHorse(horseNumber, currentPb))
                {
                    IsBackground = true
                };
                t.Start();
            }
        }

        private void RunHorse(int number, ProgressBar pb)
        {
            while (pb.Value < 100)
            {
                int speed;
                lock (rnd)
                {
                    speed = rnd.Next(1, 5);
                }

                pb.Invoke((MethodInvoker)(() =>
                {
                    pb.Value = Math.Min(100, pb.Value + speed);
                }));

                Thread.Sleep(50);
            }

            lock (raceLock)
            {
                int place = raceResults.Count + 1;
                raceResults.Add($"{place} место — Лошадь №{number}");

                if (raceResults.Count == 5)
                {
                    this.Invoke((MethodInvoker)(() =>
                    {
                        listResults2.Items.AddRange(raceResults.ToArray());
                        btnRace2.Enabled = true;
                    }));
                }
            }
        }

        // ЗАДАНИЕ 3
        private async void btnCalc3_Click(object sender, EventArgs e)
        {
            if (!BigInteger.TryParse(txtLimit3.Text, out BigInteger limit) || limit < 0)
            {
                MessageBox.Show("Введите корректное неотрицательное число.");
                return;
            }

            btnCalc3.Enabled = false;
            listFib3.Items.Clear();

            List<BigInteger> numbers = await Task.Run(() =>
            {
                List<BigInteger> result = new List<BigInteger>();
                BigInteger a = 0, b = 1;
                while (a <= limit)
                {
                    result.Add(a);
                    BigInteger temp = a + b;
                    a = b;
                    b = temp;
                }
                return result;
            });

            foreach (var num in numbers)
            {
                listFib3.Items.Add(num.ToString());
            }

            btnCalc3.Enabled = true;
        }

        // ЗАДАНИЕ 4
        private void btnBrowse4_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtFilePath4.Text = ofd.FileName;
            }
        }

        private async void btnSearch4_Click(object sender, EventArgs e)
        {
            string path = txtFilePath4.Text;
            string word = txtWord4.Text;

            if (!File.Exists(path) || string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Проверьте путь к файлу и искомое слово.");
                return;
            }

            btnSearch4.Enabled = false;
            lblResult4.Text = "Идёт поиск...";

            string text = await File.ReadAllTextAsync(path);
            int count = await Task.Run(() =>
            {
                string pattern = $@"\b{Regex.Escape(word)}\b";
                return Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;
            });

            lblResult4.Text = $"Слово «{word}» встретилось в файле: {count} раз(а).";
            btnSearch4.Enabled = true;
        }

        // ЗАДАНИЕ 5
        private void btnSelectDir5_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                    txtDirPath5.Text = fbd.SelectedPath;
            }
        }

        private async void btnSearch5_Click(object sender, EventArgs e)
        {
            string dirPath = txtDirPath5.Text;
            string word = txtWord5.Text;

            if (!Directory.Exists(dirPath) || string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Укажите существующую директорию и слово для поиска.");
                return;
            }

            btnSearch5.Enabled = false;
            txtReport5.Text = "Сканирование файлов и поддиректорий...";

            string report = await Task.Run(async () =>
            {
                StringBuilder sb = new StringBuilder();
                string pattern = $@"\b{Regex.Escape(word)}\b";
                string[] files = Directory.GetFiles(dirPath, "*.*", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    try
                    {
                        string content = await File.ReadAllTextAsync(file);
                        int count = Regex.Matches(content, pattern, RegexOptions.IgnoreCase).Count;

                        if (count > 0)
                        {
                            sb.AppendLine($"Название файла: {Path.GetFileName(file)}");
                            sb.AppendLine($"Путь к файлу: {file}");
                            sb.AppendLine($"Количество вхождений слова: {count}");
                            sb.AppendLine(new string('-', 45));
                        }
                    }
                    catch {  }
                }

                return sb.Length > 0 ? sb.ToString() : "Совпадений не найдено.";
            });

            txtReport5.Text = report;
            btnSearch5.Enabled = true;
        }
    }

    public class ColoredProgressBar : ProgressBar
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BarColor { get; set; } = Color.Green;

        public ColoredProgressBar()
        {
            this.SetStyle(ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rec = e.ClipRectangle;
            rec.Width = (int)(rec.Width * ((double)Value / Maximum));
            if (ProgressBarRenderer.IsSupported)
                ProgressBarRenderer.DrawHorizontalBar(e.Graphics, e.ClipRectangle);
            using (SolidBrush brush = new SolidBrush(BarColor))
            {
                e.Graphics.FillRectangle(brush, 0, 0, rec.Width, rec.Height);
            }
        }
    }
}

