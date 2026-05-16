using System;
using System.Windows.Forms;
using StretchApp.src.models;

namespace StretchApp.src.views
{
    public partial class AddTask : UserControl
    {
        private string _selectedPriority = "";
        private string _selectedStatus = "";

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
            btnLow.Click += (s, e) => {
                _selectedPriority = "Low";
                SetActiveButton(btnLow, new Button[] { btnLow, btnMedium, btnHigh });
            };

            btnMedium.Click += (s, e) => {
                _selectedPriority = "Medium";
                SetActiveButton(btnMedium, new Button[] { btnLow, btnMedium, btnHigh });
            };

            btnHigh.Click += (s, e) => {
                _selectedPriority = "High";
                SetActiveButton(btnHigh, new Button[] { btnLow, btnMedium, btnHigh });
            };

            btnNotStarted.Click += (s, e) => {
                _selectedStatus = "Not Started";
                SetActiveButton(btnNotStarted, new Button[] { btnNotStarted, btnOngoing, btnCompleted });
            };

            btnOngoing.Click += (s, e) => {
                _selectedStatus = "Ongoing";
                SetActiveButton(btnOngoing, new Button[] { btnNotStarted, btnOngoing, btnCompleted });
            };

            btnCompleted.Click += (s, e) => {
                _selectedStatus = "Completed";
                SetActiveButton(btnCompleted, new Button[] { btnNotStarted, btnOngoing, btnCompleted });
            };

            btnAddTasks.Click += btnAddTasks_Click;
            btnCancel.Click += (s, e) => this.ParentForm?.Close();
        }

        private void btnAddTasks_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
            {
                MessageBox.Show("Please enter a Task Title.", "Validation Error");
                return; 
            }

            if (string.IsNullOrEmpty(_selectedPriority))
            {
                MessageBox.Show("Please select a Priority level.", "Validation Error");
                return;
            }

            if (string.IsNullOrEmpty(_selectedStatus))
            {
                MessageBox.Show("Please select a Status.", "Validation Error");
                return;
            }

            if (dtpDeadline.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("The deadline cannot be in the past.", "Validation Error");
                return;
            }

            if (this.ParentForm != null)
            {
                this.ParentForm.DialogResult = DialogResult.OK;
                this.ParentForm.Close();
            }
        }
        private void SetActiveButton(Button selected, Button[] group)
        {
            foreach (var btn in group)
            {
               
                btn.BackColor = Color.FromArgb(117, 86, 84);
                btn.ForeColor = Color.White;
            }

            
            selected.BackColor = Color.FromArgb(233, 212, 187);
            selected.ForeColor = Color.Black;
        }
        private void PriorityButton_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            _selectedPriority = clicked.Text;
            SetActiveButton(clicked, new Button[] { btnLow, btnMedium, btnHigh });
        }
    }
}