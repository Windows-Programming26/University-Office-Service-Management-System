
using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace University_Office_Service_Management_System
{
    public partial class Form1 : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private CheckBox chkRemember;
        private Button btnLogin;

        public Form1()
        {
            InitializeComponent();
            CreateLoginForm();
        }

        private void CreateLoginForm()
        {
            Text = "University Office Service Management System";
            Size = new Size(550, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label heading = new Label();
            heading.Text = "UNIVERSITY OFFICE";
            heading.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(25, 55, 100);
            heading.AutoSize = true;
            heading.Location = new Point(130, 35);
            Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "SERVICE MANAGEMENT SYSTEM";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.AutoSize = true;
            subtitle.Location = new Point(145, 80);
            Controls.Add(subtitle);

            Label lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Location = new Point(85, 145);
            lblUsername.AutoSize = true;
            Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(85, 170);
            txtUsername.Size = new Size(360, 30);
            Controls.Add(txtUsername);

            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Location = new Point(85, 220);
            lblPassword.AutoSize = true;
            Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(85, 245);
            txtPassword.Size = new Size(360, 30);
            txtPassword.UseSystemPasswordChar = true;
            Controls.Add(txtPassword);

            Label lblRole = new Label();
            lblRole.Text = "Login as";
            lblRole.Location = new Point(85, 295);
            lblRole.AutoSize = true;
            Controls.Add(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(85, 320);
            cmbRole.Size = new Size(360, 30);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new string[]
            {
                "Student",
                "Staff",
                "Administrator"
            });
            Controls.Add(cmbRole);

            chkRemember = new CheckBox();
            chkRemember.Text = "Remember me";
            chkRemember.Location = new Point(85, 370);
            chkRemember.AutoSize = true;
            Controls.Add(chkRemember);

            btnLogin = new Button();
            btnLogin.Text = "LOGIN";
            btnLogin.Location = new Point(85, 415);
            btnLogin.Size = new Size(360, 40);
            btnLogin.BackColor = Color.FromArgb(25, 55, 100);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please enter your username, password and select a role.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show("Login interface is working!");
        }
    }
}
