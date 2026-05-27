namespace SectionB_1._2
{
    public partial class GreetingForm : Form
    {
        public GreetingForm(string name)
        {
            InitializeComponent();
            lblGreeting.Text = $"Hello {name}!";
        }

        private void GreetingForm_Load(object sender, EventArgs e)
        {

        }
    }
}
