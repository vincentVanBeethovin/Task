using System;
using System.Collections.Generic;
using System.Text;

namespace StretchApp.src.models 
{ 
    public class Task   
    {
        public string Title { get; set; }
        public string Notes { get; set; }
        public DateTime Deadline { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
