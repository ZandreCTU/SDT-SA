using SectionC.Models;

namespace SectionC
{
    public partial class Form1 : Form
    {
        private MobilePhoneList phoneList = new MobilePhoneList();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblOutput_Load(object sender, EventArgs e)
        {

        }

        private int txtCode_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtCode.Text, out int code))
            {
                return code;
            }
            else
            {
                MessageBox.Show("Please enter a valid integer for the code.");
                return -1; // Return -1 or any default value to indicate invalid input
            }

        }

        private string txtMake_TextChanged(object sender, EventArgs e)
        {
            string make = txtMake.Text;
            return make;
        }

        private int txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtQuantity.Text, out int quantity))
            {
                return quantity;
            }
            else
            {
                MessageBox.Show("Please enter a valid integer for the quantity.");
                return -1; // Return -1 or any default value to indicate invalid input
            }
        }

        public void BtnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCode.Text, out int code) &&
                !string.IsNullOrWhiteSpace(txtMake.Text) &&
                int.TryParse(txtQuantity.Text, out int quantity))
            {
                MobilePhone phone = new MobilePhone(code, txtMake.Text, quantity);
                phoneList.Add(phone);
                lblOutput.Text = "Record Added";
                ClearFields();
            }
            else
            {
                lblOutput.Text = "Invalid input. Please check your entries.";
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCode.Text, out int code))
            {
                MobilePhone phone = phoneList.Find(code);
                if (phone != null)
                {
                    phoneList.Remove(phone);
                    lblOutput.Text = "Record Found";
                    ClearFields();
                }
                else
                {
                    lblOutput.Text = "Record NOT Found";
                }
            }
            else
            {
                lblOutput.Text = "Invalid code. Please enter a valid integer.";
            }
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCode.Text, out int code))
            {
                MobilePhone phone = phoneList.Find(code);
                if (phone != null)
                {
                    lblOutput.Text = "Record Deleted";
                    ClearFields();
                }
                else
                {
                    lblOutput.Text = "Record NOT Found";
                }
            }
            else
            {
                lblOutput.Text = "Invalid code. Please enter a valid integer.";
            }
        }

        private void ClearFields()
        {
            txtCode.Clear();
            txtMake.Clear();
            txtQuantity.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
