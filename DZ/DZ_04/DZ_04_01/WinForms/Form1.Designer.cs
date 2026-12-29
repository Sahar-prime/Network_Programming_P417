namespace WinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;

        // Контролы Вкладки 1
        private System.Windows.Forms.Label lblTitlePrompt;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Button btnStartTest;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;

        // Контролы Вкладки 2
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.DataGridView dgvProcesses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPid;
        private System.Windows.Forms.Label lblCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            lblStatus = new Label();
            btnClose = new Button();
            btnStartTest = new Button();
            txtTitle = new TextBox();
            lblTitlePrompt = new Label();
            tabPage2 = new TabPage();
            lblCount = new Label();
            dgvProcesses = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colPid = new DataGridViewTextBoxColumn();
            btnFind = new Button();
            txtFilter = new TextBox();
            lblSearch = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProcesses).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(472, 330);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblStatus);
            tabPage1.Controls.Add(btnClose);
            tabPage1.Controls.Add(btnStartTest);
            tabPage1.Controls.Add(txtTitle);
            tabPage1.Controls.Add(lblTitlePrompt);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(3, 2, 3, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 2, 3, 2);
            tabPage1.Size = new Size(464, 302);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Задание 1 (Закрытие окна)";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(18, 116);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(126, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Ожидание действий...";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(242, 71);
            btnClose.Margin = new Padding(3, 2, 3, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(201, 30);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть (WM_CLOSE)";
            btnClose.Click += btnClose_Click;
            // 
            // btnStartTest
            // 
            btnStartTest.Location = new Point(18, 71);
            btnStartTest.Margin = new Padding(3, 2, 3, 2);
            btnStartTest.Name = "btnStartTest";
            btnStartTest.Size = new Size(201, 30);
            btnStartTest.TabIndex = 2;
            btnStartTest.Text = "Запустить тестовое окно";
            btnStartTest.Click += btnStartTest_Click;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(18, 38);
            txtTitle.Margin = new Padding(3, 2, 3, 2);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(425, 23);
            txtTitle.TabIndex = 3;
            // 
            // lblTitlePrompt
            // 
            lblTitlePrompt.AutoSize = true;
            lblTitlePrompt.Location = new Point(18, 19);
            lblTitlePrompt.Name = "lblTitlePrompt";
            lblTitlePrompt.Size = new Size(97, 15);
            lblTitlePrompt.TabIndex = 4;
            lblTitlePrompt.Text = "Заголовок окна:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblCount);
            tabPage2.Controls.Add(dgvProcesses);
            tabPage2.Controls.Add(btnFind);
            tabPage2.Controls.Add(txtFilter);
            tabPage2.Controls.Add(lblSearch);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(3, 2, 3, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 2, 3, 2);
            tabPage2.Size = new Size(464, 302);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Задание 2 (Поиск процессов)";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(18, 276);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(161, 15);
            lblCount.TabIndex = 0;
            lblCount.Text = "Всего найдено процессов: 0";
            // 
            // dgvProcesses
            // 
            dgvProcesses.AllowUserToAddRows = false;
            dgvProcesses.AllowUserToDeleteRows = false;
            dgvProcesses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProcesses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProcesses.Columns.AddRange(new DataGridViewColumn[] { colName, colPid });
            dgvProcesses.Location = new Point(18, 66);
            dgvProcesses.Margin = new Padding(3, 2, 3, 2);
            dgvProcesses.Name = "dgvProcesses";
            dgvProcesses.ReadOnly = true;
            dgvProcesses.RowHeadersVisible = false;
            dgvProcesses.Size = new Size(424, 199);
            dgvProcesses.TabIndex = 1;
            // 
            // colName
            // 
            colName.FillWeight = 70F;
            colName.HeaderText = "Имя процесса";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPid
            // 
            colPid.FillWeight = 30F;
            colPid.HeaderText = "PID";
            colPid.Name = "colPid";
            colPid.ReadOnly = true;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(337, 34);
            btnFind.Margin = new Padding(3, 2, 3, 2);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(105, 22);
            btnFind.TabIndex = 2;
            btnFind.Text = "Найти";
            btnFind.Click += btnFind_Click;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(18, 33);
            txtFilter.Margin = new Padding(3, 2, 3, 2);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(307, 23);
            txtFilter.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(18, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(177, 15);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Введите подстроку для поиска:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 330);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Модуль 4 — WinForms (Задания 1–3)";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProcesses).EndInit();
            ResumeLayout(false);
        }
    }
}
