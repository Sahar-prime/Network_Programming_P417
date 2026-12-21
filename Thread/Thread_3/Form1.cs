namespace Thread_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Task_7
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int[] numbers = new int[10000];
            Random rand = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rand.Next(1, 100000);

            int min = 0, max = 0;
            double avg = 0;

            Thread managerThread = new Thread(() =>
            {
                Thread tMin = new Thread(() => min = numbers.Min());
                Thread tMax = new Thread(() => max = numbers.Max());
                Thread tAvg = new Thread(() => avg = numbers.Average());

                tMin.Start(); tMax.Start(); tAvg.Start();
                tMin.Join(); tMax.Join(); tAvg.Join();

                this.Invoke(new Action(() =>
                {
                    lblMin.Text = $"Минимум: {min}";
                    lblMax.Text = $"Максимум: {max}";
                    lblAvg.Text = $"Среднее: {avg:F2}";
                }));

                Thread tFile = new Thread(() =>
                {
                    string path = Path.Combine(Environment.
                        GetFolderPath(Environment.SpecialFolder.Desktop),
                        "result_gui.txt");
                    using (StreamWriter sw = new StreamWriter(path))
                    {
                        sw.WriteLine($"Min: {min}, Max: {max}, Avg: {avg:F2}");
                        sw.WriteLine(string.Join(", ", numbers));
                    }
                    lblStatus.Invoke(new Action(() => lblStatus.Text = "Файл сохранен!"));
                });
                tFile.Start();
            });
            managerThread.IsBackground = true;
            managerThread.Start();
        }

    }
}