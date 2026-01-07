namespace WinForms.Object_Orientd_Programming
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextShape triangle = new TextShape();
            triangle.letter = "X";
            triangle.height = 9;
            triangle.DrawTringle();
            textBox1.Text = triangle.result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextShape rectangle = new TextShape(5, 4);
            rectangle.letter = "O";
            rectangle.DrawRectangle();
            textBox1.Text = rectangle.result;
        }
    }
}
