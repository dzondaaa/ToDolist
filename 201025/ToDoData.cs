using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _201025
{
    public class ToDoData
    {
        public int Id;
        public string Title;
        public string Description;
        public bool Done;

        public ToDoData(int id, string title, string desc, bool done)
        {
            this.Id = id;
            this.Title = title;
            this.Description = desc;
            this.Done = done;
        }
        public ToDoData()
        {

        }
    }
}
