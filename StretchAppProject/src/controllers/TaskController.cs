using StretchApp.src.services;
using StretchApp.src.views;
using StretchApp.src.models;
using System.Windows.Forms;
using System.Drawing;

namespace StretchApp.src.controllers
{
    public class TaskController
    {
        private TaskService _service = TaskService.Instance;
        private TaskBoard _view;

        public TaskController(TaskBoard view)
        {
            _view = view;
        }

        public void LoadAllTasks()
        {
            _view.DisplayTasks(_service.GetAllTasks());
        }

        public void HandleAddTask()
        {
            using (Form form = CreatePopupForm("Add Task"))
            {
                AddTask addTaskUI = new AddTask { Dock = DockStyle.Fill };
                form.Controls.Add(addTaskUI);

                
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var task = new StretchApp.src.models.Task
                    {
                        Title = addTaskUI.TaskTitle,
                        Notes = addTaskUI.TaskNotes,
                        Deadline = addTaskUI.TaskDeadline,
                        Priority = addTaskUI.TaskPriority,
                        Status = addTaskUI.TaskStatus,
                        CreatedAt = DateTime.Now
                    };

                    _service.AddTask(task);
                    LoadAllTasks();
                }
            }
        }

        public void HandleEditTask(StretchApp.src.models.Task task)
        {
            using (Form form = CreatePopupForm("Edit Task"))
            {
                AddTask editUI = new AddTask { Dock = DockStyle.Fill };

              
                editUI.Controls["txtTaskTitle"].Text = task.Title;
                editUI.Controls["txtNotes"].Text = task.Notes;
               
                form.Controls.Add(editUI);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    

                    task.Title = editUI.TaskTitle;
                    task.Notes = editUI.TaskNotes;
                    task.Deadline = editUI.TaskDeadline;
                    task.Priority = editUI.TaskPriority;
                    task.Status = editUI.TaskStatus;

                    LoadAllTasks();
                }
            }
        }

       
        public void HandleDeleteTask(StretchApp.src.models.Task task)
        {
            var result = MessageBox.Show($"Delete '{task.Title}'?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                _service.DeleteTask(task);
                LoadAllTasks();
            }
        }

        public void FilterByPriority(string priority)
        {
            _view.DisplayTasks(_service.FilterByPriority(priority));
        }

        public void HandleSearch(string text)
        {
            if (text == "Search Tasks..." || string.IsNullOrWhiteSpace(text)) return;
            _view.DisplayTasks(_service.SearchTasks(text));
        }

        public void HandleSearchFocus(bool gainingFocus)
        {
            var txt = _view.SearchBox;
            if (gainingFocus && txt.Text == "Search Tasks...")
            {
                txt.Text = "";
                txt.ForeColor = Color.Black;
            }
            else if (!gainingFocus && string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = "Search Tasks...";
                txt.ForeColor = Color.Gray;
            }
        }

      
        private Form CreatePopupForm(string title)
        {
            return new Form
            {
                Text = title,
                Size = new Size(512, 643),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
        }
    }
}