namespace StretchApp.src.views
{ 
    partial class TaskBoard
    {

      
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWorkLoadDashboard = new Label();
            lblManage = new Label();
            txtSearch = new TextBox();
            btnAll = new Button();
            btnHigh = new Button();
            btnMedium = new Button();
            btnLow = new Button();
            flpTask = new FlowLayoutPanel();
            btnAddTask = new Button();
            SuspendLayout();
            // 
            // lblWorkLoadDashboard
            // 
            lblWorkLoadDashboard.AutoSize = true;
            lblWorkLoadDashboard.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWorkLoadDashboard.Location = new Point(19, 15);
            lblWorkLoadDashboard.Name = "lblWorkLoadDashboard";
            lblWorkLoadDashboard.Size = new Size(241, 31);
            lblWorkLoadDashboard.TabIndex = 0;
            lblWorkLoadDashboard.Text = "Workload Dashboard";
            // 
            // lblManage
            // 
            lblManage.AutoSize = true;
            lblManage.Location = new Point(43, 60);
            lblManage.Name = "lblManage";
            lblManage.Size = new Size(314, 20);
            lblManage.TabIndex = 1;
            lblManage.Text = "Manage your academic tasks and assignments";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(19, 107);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(168, 27);
            txtSearch.TabIndex = 2;
            txtSearch.Text = "Search Tasks...";
            // 
            // btnAll
            // 
            btnAll.BackColor = Color.FromArgb(117, 86, 84);
            btnAll.FlatStyle = FlatStyle.Flat;
            btnAll.ForeColor = SystemColors.ControlLightLight;
            btnAll.Location = new Point(193, 106);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(51, 29);
            btnAll.TabIndex = 3;
            btnAll.Text = "All";
            btnAll.UseVisualStyleBackColor = false;
            btnAll.Click += btnAll_Click;
            // 
            // btnHigh
            // 
            btnHigh.BackColor = Color.WhiteSmoke;
            btnHigh.FlatStyle = FlatStyle.Flat;
            btnHigh.Location = new Point(250, 107);
            btnHigh.Name = "btnHigh";
            btnHigh.Size = new Size(94, 29);
            btnHigh.TabIndex = 4;
            btnHigh.Text = "High";
            btnHigh.UseVisualStyleBackColor = false;
            btnHigh.Click += btnHigh_Click;
            // 
            // btnMedium
            // 
            btnMedium.BackColor = Color.WhiteSmoke;
            btnMedium.FlatStyle = FlatStyle.Flat;
            btnMedium.Location = new Point(350, 107);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(94, 29);
            btnMedium.TabIndex = 5;
            btnMedium.Text = "Medium";
            btnMedium.UseVisualStyleBackColor = false;
            btnMedium.Click += btnMedium_Click;
            // 
            // btnLow
            // 
            btnLow.BackColor = Color.WhiteSmoke;
            btnLow.FlatStyle = FlatStyle.Flat;
            btnLow.Location = new Point(450, 107);
            btnLow.Name = "btnLow";
            btnLow.Size = new Size(94, 29);
            btnLow.TabIndex = 6;
            btnLow.Text = "Low";
            btnLow.UseVisualStyleBackColor = false;
            btnLow.Click += btnLow_Click;
            // 
            // flpTask
            // 
            flpTask.Location = new Point(19, 142);
            flpTask.Name = "flpTask";
            flpTask.Size = new Size(660, 760);
            flpTask.TabIndex = 8;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.FromArgb(117, 86, 84);
            btnAddTask.FlatStyle = FlatStyle.Flat;
            btnAddTask.ForeColor = SystemColors.ControlLightLight;
            btnAddTask.Location = new Point(550, 107);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(129, 29);
            btnAddTask.TabIndex = 9;
            btnAddTask.Text = "+ Add Task";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // TaskBoardView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 214, 192);
            Controls.Add(btnAddTask);
            Controls.Add(flpTask);
            Controls.Add(btnLow);
            Controls.Add(btnMedium);
            Controls.Add(btnHigh);
            Controls.Add(btnAll);
            Controls.Add(txtSearch);
            Controls.Add(lblManage);
            Controls.Add(lblWorkLoadDashboard);
            Name = "TaskBoardView";
            Size = new Size(700, 920);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWorkLoadDashboard;
        private Label lblManage;
        private TextBox txtSearch;
        private Button btnAll;
        private Button btnHigh;
        private Button btnMedium; 
        private Button btnLow;
        private FlowLayoutPanel flpTask;
        private Button btnAddTask;
    }
}
