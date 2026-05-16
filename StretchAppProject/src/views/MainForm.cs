using System;
using System.Windows.Forms;
using System.Drawing;

namespace StretchApp.src.views
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            
            TaskBoard board = new TaskBoard();
            board.Dock = DockStyle.Fill;
            this.Controls.Add(board);
        }
    }   
} 