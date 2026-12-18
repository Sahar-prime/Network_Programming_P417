namespace Thread_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Task_6
        private void btnStart_Click(object sender, EventArgs e)
        {
            listBoxOutput.Items.Clear();
            int start = int.Parse(txtStart.Text);
            int end = int.Parse(txtEnd.Text);
            int count = int.Parse(txtThreads.Text);

            for (int i = 0; i < count; i++)
            {
                int id = i + 1;
                Thread t = new Thread(() =>
                {
                    for (int j = start; j <= end; j++)
                    {
                        string msg = $"Поток #{id}: {j}";
                        listBoxOutput.
                        Invoke(new Action(() =>
                            listBoxOutput.Items.Add(msg)));
                        Thread.Sleep(30);
                    }
                }
                );
                t.IsBackground = true;
                t.Start();
            }
        }
    }
}
