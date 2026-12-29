namespace WinFormsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            using (Semaphore semaphore = new Semaphore(3, 3, "Global\\TopAcademy_Hw4_ThreeInstances"))
            {
                if (!semaphore.WaitOne(0))
                {
                    MessageBox.Show(
                        "Уже запущено 3 копии приложения. Четвертая копия будет закрыта.",
                        "Ограничение запуска (Задание 3)",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    ApplicationConfiguration.Initialize();
                    Application.Run(new Form1());
                }
                finally
                {
                    semaphore.Release();
                }
            }
        }
    }
}
