namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            this.BackColor = Color.FromArgb(rand.Next(255), rand.Next(255), rand.Next(202));

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
