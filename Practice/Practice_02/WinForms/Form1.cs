namespace WinForms
{
    public partial class Form1 : Form
    {
        private Mutex mutex = new Mutex();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartTask6_Click(object sender, EventArgs e)
        {
            listBoxTask6.Items.Clear();
            btnStartTask6.Enabled = false;

            Thread t1 = new Thread(PrintAscending);
            Thread t2 = new Thread(PrintDescending);

            t1.Start();
            Thread.Sleep(50);
            t2.Start();
        }

        private void AddLogTask6(string text)
        {
            if (listBoxTask6.InvokeRequired)
                listBoxTask6.Invoke(new Action(() => listBoxTask6.Items.Add(text)));
            else
                listBoxTask6.Items.Add(text);
        }

        private void PrintAscending()
        {
            mutex.WaitOne();
            try
            {
                AddLogTask6("--- Поток 1 (0 -> 20) ---");
                for (int i = 0; i <= 20; i++)
                {
                    AddLogTask6(i.ToString());
                    Thread.Sleep(40);
                }
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }

        private void PrintDescending()
        {
            mutex.WaitOne();
            try
            {
                AddLogTask6("--- Поток 2 (10 -> 0) ---");
                for (int i = 10; i >= 0; i--)
                {
                    AddLogTask6(i.ToString());
                    Thread.Sleep(40);
                }
            }
            finally
            {
                mutex.ReleaseMutex();
                this.Invoke(new Action(() => btnStartTask6.Enabled = true));
            }
        }

        private void btnRunTask7_Click(object sender, EventArgs e)
        {
            txtResultTask7.Clear();
            btnRunTask7.Enabled = false;

            int[] numbers = { 12, 7, 33, 19, 4 };
            AppendTextTask7("Исходный массив: " + string.Join(", ", numbers));

            Thread t1 = new Thread(ModifyArray!);
            Thread t2 = new Thread(FindMaxAndPrint!);

            t1.Start(numbers);
            Thread.Sleep(50);
            t2.Start(numbers);
        }

        private void AppendTextTask7(string text)
        {
            if (txtResultTask7.InvokeRequired)
                txtResultTask7.Invoke(new Action(() 
                    => txtResultTask7.AppendText(text + Environment.NewLine)));
            else
                txtResultTask7.AppendText(text + Environment.NewLine);
        }

        private void ModifyArray(object obj)
        {
            int[] arr = (int[])obj;
            Random rnd = new Random();

            mutex.WaitOne();
            try
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] += rnd.Next(1, 25);
                }
                AppendTextTask7("Поток 1: массив успешно изменён.");
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }

        private void FindMaxAndPrint(object obj)
        {
            int[] arr = (int[])obj;

            mutex.WaitOne();
            try
            {
                int max = arr.Max();
                AppendTextTask7("Модифицированный массив: "
                    + string.Join(", ", arr));
                AppendTextTask7("Максимальный элемент: " + max);
            }
            finally
            {
                mutex.ReleaseMutex();
                this.Invoke(new Action(() => btnRunTask7.Enabled = true));
            }
        }
    }
}