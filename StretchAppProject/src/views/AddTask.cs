using System;
using System.Windows.Forms;
using StretchApp.src.models;

namespace StretchApp.src.views
{
    public partial class AddTask : UserControl
    {
        // We keep these to track UI state locally
        private string _selectedPriority = "Low";
        private string _selectedStatus = "Not Started";

        // This property allows the Controller to grab the data when needed
        public string TaskTitle => txtTaskTitle.Text;
        public string TaskNotes => txtNotes.Text;
        public DateTime TaskDeadline => dtpDeadline.Value;
        public string TaskPriority => _selectedPriority;
        public string TaskStatus => _selectedStatus;

        public AddTask()
        {
            InitializeComponent();
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            // Priority
            btnLow.Click += (s, e) => _selectedPriority = "Low";
            btnMedium.Click += (s, e) => _selectedPriority = "Medium";
            btnHigh.Click += (s, e) => _selectedPriority = "High";

            // Status
            btnNotStarted.Click += (s, e) => _selectedStatus = "Not Started";
            btnOngoing.Click += (s, e) => _selectedStatus = "Ongoing";
            btnCompleted.Click += (s, e) => _selectedStatus = "Completed";

            // Buttons simply signal that the user is done
            btnAddTasks.Click += btnAddTasks_Click;
            btnCancel.Click += (s, e) => this.ParentForm?.Close();
        }

        private void btnAddTasks_Click(object sender, EventArgs e)
        {
            // We tell the form it's okay to close; 
            // The Controller will then read the properties from this class.
            if (this.ParentForm != null)
            {
                this.ParentForm.DialogResult = DialogResult.OK;
                this.ParentForm.Close();
            }
        }
    }
}