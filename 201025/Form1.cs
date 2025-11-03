namespace _201025
{
    public partial class Form1 : Form
    {
        List<ToDoData> todos = new List<ToDoData>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFromFile();
            RenderToDos();
        }
        private void LoadFromFile()
        {
            todos.Add(
                new ToDoData(0, "Goonit", "Test vytrvalosti", false)
                );
            todos.Add(
                new ToDoData(1, "Poslouchat tatÌnka", "Budu hodn˝ syn·Ëek", false)
                );
            todos.Add(
                new ToDoData(2, "Poslouchat Maty·öe", "Aù se m˘ûe vygoonit na Kryötof˘v obliËej", false)
                );

        }
        private void RenderToDos()
        {
            foreach (var data in todos)
            {
                var todoControl = new ToDo();
                todoControl.SetData(data);
                flowLayoutPanel1.Controls.Add(todoControl);
            }
        }

        private void toDo1_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
