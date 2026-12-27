using System.Numerics;

namespace DZ_03_01
{
    public partial class Form1 : Form
    {
        private class ThreadController
        {
            public volatile bool IsRunning = true;
            public volatile bool IsPaused = false;
        }

        private Thread? _primeThread;
        private ThreadController? _primeController;

        private Thread? _fibThread;
        private ThreadController? _fibController;

        public Form1()
        {
            InitializeComponent();
        }

        // ПРОСТЫЕ ЧИСЛА (Задания 1, 3, 4, 5)
        private void btnPrimeStart_Click(object sender, EventArgs e)
        {
            // Задание 5
            StopPrimeThread();

            // Задание 1
            long min = 2;
            if (!string.IsNullOrWhiteSpace(txtPrimeMin.Text) 
                && long.TryParse(txtPrimeMin.Text,
                out long parsedMin))
            {
                min = Math.Max(2, parsedMin);
            }

            long? max = null;
            if (!string.IsNullOrWhiteSpace(txtPrimeMax.Text) 
                && long.TryParse(txtPrimeMax.Text,
                out long parsedMax))
            {
                max = parsedMax;
            }

            if (max.HasValue && min > max.Value)
            {
                MessageBox.Show("Нижняя граница простых чисел не может быть больше верхней.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstPrimes.Items.Clear();

            var controller = new ThreadController();
            _primeController = controller;

            _primeThread = new Thread(() 
                => GeneratePrimes(min, max, controller))
            {
                IsBackground = true
            };
            _primeThread.Start();
        }

        private void GeneratePrimes(long min, long? max,
            ThreadController controller)
        {
            try
            {
                for (long number = min; !max.HasValue 
                    || number <= max.Value; number++)
                {
                    // Задание 3
                    if (!controller.IsRunning) break;

                    // Задание 4
                    while (controller.IsPaused)
                    {
                        if (!controller.IsRunning) return;
                        Thread.Sleep(50);
                    }

                    if (IsPrime(number))
                    {
                        long current = number;
                        BeginInvoke(new Action(() =>
                        {
                            if (controller.IsRunning
                            && !IsDisposed)
                            {
                                lstPrimes.Items.Add(current);
                                lstPrimes.TopIndex = 
                                lstPrimes.Items.Count - 1;
                            }
                        }));
                        Thread.Sleep(50);
                    }

                    if (number == long.MaxValue) break;
                }
            }
            catch (ObjectDisposedException)
            {
               
            }
        }

        private bool IsPrime(long number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            long boundary = 
                (long)Math.Floor(Math.Sqrt(number));
            for (long i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private void btnPrimePause_Click(object sender, EventArgs e)
        {
            if (_primeController != null)
                _primeController.IsPaused = true;
        }

        private void btnPrimeResume_Click(object sender, EventArgs e)
        {
            if (_primeController != null)
                _primeController.IsPaused = false;
        }

        private void btnPrimeStop_Click(object sender, EventArgs e)
        {
            StopPrimeThread();
        }

        private void StopPrimeThread()
        {
            if (_primeController != null)
            {
                _primeController.IsRunning = false;
                _primeController.IsPaused = false;
                _primeController = null;
            }
            _primeThread = null;
        }

        // ЧИСЛА ФИБОНАЧЧИ (Задания 2, 3, 4, 5)
        private void btnFibStart_Click(object sender, EventArgs e)
        {
            // Задание 5
            StopFibThread();

            BigInteger min = 0;
            if (!string.IsNullOrWhiteSpace(txtFibMin.Text) 
                && BigInteger.TryParse(txtFibMin.Text,
                out BigInteger parsedMin))
            {
                min = parsedMin < 0 ? 0 : parsedMin;
            }

            BigInteger? max = null;
            if (!string.IsNullOrWhiteSpace(txtFibMax.Text)
                && BigInteger.TryParse(txtFibMax.Text,
                out BigInteger parsedMax))
            {
                max = parsedMax;
            }

            if (max.HasValue && min > max.Value)
            {
                MessageBox.
                    Show("Нижняя граница чисел Фибоначчи не может быть больше верхней.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstFib.Items.Clear();

            var controller = new ThreadController();
            _fibController = controller;

            _fibThread = new Thread(() 
                => GenerateFibonacci(min, max, controller))
            {
                IsBackground = true
            };
            _fibThread.Start();
        }

        private void GenerateFibonacci(BigInteger min,
            BigInteger? max, ThreadController controller)
        {
            try
            {
                BigInteger a = 0;
                BigInteger b = 1;

                while (!max.HasValue || a <= max.Value)
                {
                    if (!controller.IsRunning) break;

                    while (controller.IsPaused)
                    {
                        if (!controller.IsRunning) return;
                        Thread.Sleep(50);
                    }

                    if (a >= min)
                    {
                        BigInteger current = a;
                        BeginInvoke(new Action(() =>
                        {
                            if (controller.IsRunning && !IsDisposed)
                            {
                                lstFib.Items.Add(current);
                                lstFib.TopIndex = lstFib.Items.Count - 1;
                            }
                        }));
                        Thread.Sleep(100);
                    }

                    BigInteger next = a + b;
                    a = b;
                    b = next;
                }
            }
            catch (ObjectDisposedException)
            {
                
            }
        }

        private void btnFibPause_Click(object sender, EventArgs e)
        {
            if (_fibController != null)
                _fibController.IsPaused = true;
        }

        private void btnFibResume_Click(object sender, EventArgs e)
        {
            if (_fibController != null)
                _fibController.IsPaused = false;
        }

        private void btnFibStop_Click(object sender, EventArgs e)
        {
            StopFibThread();
        }

        private void StopFibThread()
        {
            if (_fibController != null)
            {
                _fibController.IsRunning = false;
                _fibController.IsPaused = false;
                _fibController = null;
            }
            _fibThread = null;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopPrimeThread();
            StopFibThread();
            base.OnFormClosing(e);
        }
    }
}