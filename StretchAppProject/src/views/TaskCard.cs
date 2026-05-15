using System;
using System.Drawing;
using System.Windows.Forms;
using StretchApp.src.models;

namespace StretchApp.src.views
{
    public partial class TaskCard : UserControl
    {
        public event Action<models.Task> OnDelete;
        public event Action<models.Task> OnEdit;

        private models.Task _currentTask;

        public TaskCard()
        {
            InitializeComponent();
            btnDelete.Click += (s, e) => OnDelete?.Invoke(_currentTask);
            btnEdit.Click += (s, e) => OnEdit?.Invoke(_currentTask);
        }

        public void SetData(models.Task task)
        {
            _currentTask = task;

            lblTitle.Text = task.Title;
            lblDeadline.Text = task.Deadline.ToShortDateString();
            lblNotes.Text = task.Notes;
            UpdatePriorityUI(task.Priority);
        }

        private void UpdatePriorityUI(string priority)
        {
            switch (priority)
            {
                case "High":
                    btnStatus.BackColor = Color.Red;
                    break;
                case "Medium":
                    btnStatus.BackColor = Color.Orange;
                    break;
                default:
                    btnStatus.BackColor = Color.Green;
                    break;
            }
            btnStatus.Text = priority;
        }
    }
}