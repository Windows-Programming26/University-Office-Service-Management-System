using System.Windows.Forms;

namespace UniverstiyOfficeService
{
    public partial class Form2 : Form
    {
        public Form2(string username)
        {
            InitializeComponent();
            label1.Text = "Welcome, " + username;
            FormClosed += (s, e) => Application.Exit();
        }

        private void label1_Click(object sender, System.EventArgs e)
        {

        }
    }
}