using System;
using System.Windows.Forms;
using System.Drawing;

namespace StretchApp.src.views
{
    public partial class AddTask : UserControl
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
            lblAddTask = new Label();
            lblTaskTitle = new Label();
            txtTaskTitle = new TextBox();
            lblPriority = new Label();
            btnLow = new Button();
            lblDeadline = new Label();
            dtpDeadline = new DateTimePicker();
            lblStatus = new Label();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnMedium = new Button();
            btnHigh = new Button();
            btnCompleted = new Button();
            btnOngoing = new Button();
            btnNotStarted = new Button();
            btnCancel = new Button();
            btnAddTasks = new Button();
            SuspendLayout();
            // 
            // lblAddTask
            // 
            lblAddTask.AutoSize = true;
            lblAddTask.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddTask.Location = new Point(21, 32);
            lblAddTask.Name = "lblAddTask";
            lblAddTask.Size = new Size(146, 41);
            lblAddTask.TabIndex = 0;
            lblAddTask.Text = "Add Task";
            // 
            // lblTaskTitle
            // 
            lblTaskTitle.AutoSize = true;
            lblTaskTitle.Location = new Point(21, 73);
            lblTaskTitle.Name = "lblTaskTitle";
            lblTaskTitle.Size = new Size(75, 20);
            lblTaskTitle.TabIndex = 1;
            lblTaskTitle.Text = "Task Title*";
            // 
            // txtTaskTitle
            // 
            txtTaskTitle.BackColor = Color.FromArgb(245, 236, 227);
            txtTaskTitle.Location = new Point(21, 96);
            txtTaskTitle.Name = "txtTaskTitle";
            txtTaskTitle.Size = new Size(460, 27);
            txtTaskTitle.TabIndex = 2;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(21, 137);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(62, 20);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "Priority*";
            // 
            // btnLow
            // 
            btnLow.BackColor = Color.FromArgb(233, 212, 187);
            btnLow.FlatStyle = FlatStyle.Flat;
            btnLow.Location = new Point(21, 165);
            btnLow.Name = "btnLow";
            btnLow.Size = new Size(149, 40);
            btnLow.TabIndex = 4;
            btnLow.Text = "Low";
            btnLow.UseVisualStyleBackColor = false;
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.Location = new Point(21, 218);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(66, 20);
            lblDeadline.TabIndex = 7;
            lblDeadline.Text = "Dealine*";
            // 
            // dtpDeadline
            // 
            dtpDeadline.Location = new Point(21, 252);
            dtpDeadline.Name = "dtpDeadline";
            dtpDeadline.Size = new Size(459, 27);
            dtpDeadline.TabIndex = 8;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(21, 296);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(55, 20);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Status*";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(21, 395);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(48, 20);
            lblNotes.TabIndex = 13;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.FromArgb(245, 236, 227);
            txtNotes.Location = new Point(21, 429);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(459, 27);
            txtNotes.TabIndex = 14;
            // 
            // btnMedium
            // 
            btnMedium.BackColor = Color.FromArgb(117, 86, 84);
            btnMedium.FlatStyle = FlatStyle.Flat;
            btnMedium.ForeColor = SystemColors.ControlLightLight;
            btnMedium.Location = new Point(176, 165);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(149, 40);
            btnMedium.TabIndex = 15;
            btnMedium.Text = "Medium";
            btnMedium.UseVisualStyleBackColor = false;
            // 
            // btnHigh
            // 
            btnHigh.BackColor = Color.FromArgb(102, 63, 64);
            btnHigh.FlatStyle = FlatStyle.Flat;
            btnHigh.ForeColor = Color.White;
            btnHigh.Location = new Point(331, 165);
            btnHigh.Name = "btnHigh";
            btnHigh.Size = new Size(149, 40);
            btnHigh.TabIndex = 16;
            btnHigh.Text = "High";
            btnHigh.UseVisualStyleBackColor = false;
            // 
            // btnCompleted
            // 
            btnCompleted.BackColor = Color.FromArgb(102, 63, 64);
            btnCompleted.FlatStyle = FlatStyle.Flat;
            btnCompleted.ForeColor = SystemColors.ButtonHighlight;
            btnCompleted.Location = new Point(331, 327);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(149, 40);
            btnCompleted.TabIndex = 19;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = false;
            // 
            // btnOngoing
            // 
            btnOngoing.BackColor = Color.FromArgb(117, 86, 84);
            btnOngoing.FlatStyle = FlatStyle.Flat;
            btnOngoing.ForeColor = SystemColors.ControlLightLight;
            btnOngoing.Location = new Point(176, 327);
            btnOngoing.Name = "btnOngoing";
            btnOngoing.Size = new Size(149, 40);
            btnOngoing.TabIndex = 18;
            btnOngoing.Text = "Ongoing";
            btnOngoing.UseVisualStyleBackColor = false;
            // 
            // btnNotStarted
            // 
            btnNotStarted.BackColor = Color.FromArgb(233, 212, 187);
            btnNotStarted.FlatStyle = FlatStyle.Flat;
            btnNotStarted.Location = new Point(21, 327);
            btnNotStarted.Name = "btnNotStarted";
            btnNotStarted.Size = new Size(149, 40);
            btnNotStarted.TabIndex = 17;
            btnNotStarted.Text = "Not Started";
            btnNotStarted.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(21, 477);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(227, 50);
            btnCancel.TabIndex = 20;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAddTasks
            // 
            btnAddTasks.BackColor = Color.FromArgb(117, 86, 84);
            btnAddTasks.FlatStyle = FlatStyle.Flat;
            btnAddTasks.Location = new Point(254, 477);
            btnAddTasks.Name = "btnAddTasks";
            btnAddTasks.Size = new Size(227, 50);
            btnAddTasks.TabIndex = 21;
            btnAddTasks.Text = "Add Task";
            btnAddTasks.UseVisualStyleBackColor = false;
            // 
            // AddTaskForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnAddTasks);
            Controls.Add(btnCancel);
            Controls.Add(btnCompleted);
            Controls.Add(btnOngoing);
            Controls.Add(btnNotStarted);
            Controls.Add(btnHigh);
            Controls.Add(btnMedium);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(lblStatus);
            Controls.Add(dtpDeadline);
            Controls.Add(lblDeadline);
            Controls.Add(btnLow);
            Controls.Add(lblPriority);
            Controls.Add(txtTaskTitle);
            Controls.Add(lblTaskTitle);
            Controls.Add(lblAddTask);
            Name = "AddTaskForm";
            Size = new Size(512, 643);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAddTask;
        private Label lblTaskTitle;
        private TextBox txtTaskTitle;
        private Label lblPriority;
        private Button btnLow;
        private Label lblDeadline;
        private DateTimePicker dtpDeadline;
        private Label lblStatus;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnMedium;
        private Button btnHigh;
        private Button btnCompleted;
        private Button btnOngoing;
        private Button btnNotStarted;
        private Button btnCancel;
        private Button btnAddTasks;
    }
}
