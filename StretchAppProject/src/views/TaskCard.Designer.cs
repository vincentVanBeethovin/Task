namespace StretchApp.src.views
{
    partial class TaskCard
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
            chbTaskCard = new CheckBox();
            lblTitle = new Label();
            btnStatus = new Button();
            lblDeadline = new Label();
            lblNotes = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chbTaskCard
            // 
            chbTaskCard.AutoSize = true;
            chbTaskCard.Location = new Point(18, 19);
            chbTaskCard.Name = "chbTaskCard";
            chbTaskCard.Size = new Size(18, 17);
            chbTaskCard.TabIndex = 0;
            chbTaskCard.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(42, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(60, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Title:";
            // 
            // btnStatus
            // 
            btnStatus.BackColor = Color.Red;
            btnStatus.FlatStyle = FlatStyle.Flat;
            btnStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStatus.ForeColor = SystemColors.ButtonHighlight;
            btnStatus.Location = new Point(18, 52);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(94, 29);
            btnStatus.TabIndex = 2;
            btnStatus.Text = "High";
            btnStatus.UseVisualStyleBackColor = false;
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeadline.Location = new Point(118, 56);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(81, 25);
            lblDeadline.TabIndex = 3;
            lblDeadline.Text = "Deadline";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(18, 99);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(51, 20);
            lblNotes.TabIndex = 4;
            lblNotes.Text = "Notes:";
            // 
            // btnEdit
            // 
            btnEdit.BackgroundImage = Properties.Resources.Vector__1_;
            btnEdit.BackgroundImageLayout = ImageLayout.Center;
            btnEdit.Location = new Point(562, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(30, 29);
            btnEdit.TabIndex = 5;
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.BackgroundImage = Properties.Resources.Button;
            btnDelete.BackgroundImageLayout = ImageLayout.Center;
            btnDelete.Location = new Point(598, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(30, 29);
            btnDelete.TabIndex = 6;
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 236, 227);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblNotes);
            Controls.Add(lblDeadline);
            Controls.Add(btnStatus);
            Controls.Add(lblTitle);
            Controls.Add(chbTaskCard);
            Name = "TaskCard";
            Size = new Size(660, 148);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chbTaskCard;
        private Label lblTitle;
        private Button btnStatus;
        private Label lblDeadline;
        private Label lblNotes;
        private Button btnEdit;
        private Button btnDelete;
    }
}
