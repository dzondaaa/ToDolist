using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _201025
{
    public partial class ToDo : UserControl
    {
        public ToDo()
        {
            InitializeComponent();
        }
        public void SetData(ToDoData data)
        {
            todoTitle.Text = data.Title;
            description.Text = data.Description;
            checkBox1.Checked = data.Done;
        }

        private void todoTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
