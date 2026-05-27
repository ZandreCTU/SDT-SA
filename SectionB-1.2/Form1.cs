namespace SectionB_1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private string NameBox_TextChanged(object sender, EventArgs e)
        {
            string name = NameBox.Text;
            return name;
        }

       private void Btn1_Click(object sender, EventArgs e)
        {
            string name = NameBox.Text;
            if (!string.IsNullOrWhiteSpace(name))
            {
                GreetingForm greetingForm = new GreetingForm(name);
                greetingForm.Show();
            }
            else
            {
                MessageBox.Show("Please enter your name.");
            }
        }
    }
}
