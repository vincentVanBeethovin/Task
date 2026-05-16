using StretchApp.src.controllers;
using StretchApp.src.models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StretchApp.src.views
{
    public partial class TaskBoard : UserControl
    {
        private TaskController _controller;

        public TaskBoard()
        {
            InitializeComponent();
            _controller = new TaskController(this);
            SetupSearchUI();


            this.Load += new EventHandler(TaskBoard_Load);
        }

        private void TaskBoard_Load(object sender, EventArgs e)
        {
            _controller.LoadAllTasks();
            flpTask.Invalidate();
            flpTask.Update();
        }

        private void SetupSearchUI()
        {
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Text = "Search Tasks...";
            txtSearch.Enter += (s, e) => _controller.HandleSearchFocus(true);
            txtSearch.Leave += (s, e) => _controller.HandleSearchFocus(false);
            txtSearch.TextChanged += (s, e) => _controller.HandleSearch(txtSearch.Text);
        }

       
        public void DisplayTasks(List<src.models.Task> taskList)
        {
            flpTask.Controls.Clear();
            foreach (var task in taskList)
            {
                TaskCard card = new TaskCard();
                card.SetData(task);

                card.OnDelete += (t) => _controller.HandleDeleteTask(t);
                card.OnEdit += (t) => _controller.HandleEditTask(t);

                flpTask.Controls.Add(card);
            }
        }

       
        private void btnAddTask_Click(object sender, EventArgs e) => _controller.HandleAddTask();
        private void btnAll_Click(object sender, EventArgs e) => _controller.LoadAllTasks();
        private void btnHigh_Click(object sender, EventArgs e) => _controller.FilterByPriority("High");
        private void btnMedium_Click(object sender, EventArgs e) => _controller.FilterByPriority("Medium");
        private void btnLow_Click(object sender, EventArgs e) => _controller.FilterByPriority("Low"); 

       
        public TextBox SearchBox => txtSearch;
    }
}