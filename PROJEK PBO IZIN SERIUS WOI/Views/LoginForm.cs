using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuwarSuwirProduksi.Views
{
    // Form login & register sederhana
    public class LoginForm : Form
    {
        public event Func<string, string, bool> OnLogin; // returns true if success
        public event Func<string, string, bool> OnRegister;

        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblMsg;

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Suwar-Suwir UD Mutiara Rasa - Login / Register";
            this.Size = new Size(700, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblTitle = new Label { Text = "Login atau Register", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(220, 20) };
            this.Controls.Add(lblTitle);

            var lblUser = new Label { Text = "Username:", Location = new Point(120, 90), AutoSize = true };
            txtUser = new TextBox { Location = new Point(220, 85), Width = 320, Font = new Font("Segoe UI", 12) };

            var lblPass = new Label { Text = "Password:", Location = new Point(120, 140), AutoSize = true };
            txtPass = new TextBox { Location = new Point(220, 135), Width = 320, Font = new Font("Segoe UI", 12), PasswordChar = '*' };

            btnLogin = new Button { Text = "Login", Location = new Point(220, 190), Width = 150, Height = 40 };
            btnRegister = new Button { Text = "Register", Location = new Point(390, 190), Width = 150, Height = 40 };

            lblMsg = new Label { Location = new Point(120, 250), Width = 420, ForeColor = Color.Red, AutoSize = false, Height = 60 };

            this.Controls.AddRange(new Control[] { lblUser, txtUser, lblPass, txtPass, btnLogin, btnRegister, lblMsg });

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            var username = txtUser.Text.Trim();
            var password = txtPass.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMsg.Text = "Username dan password harus diisi.";
                return;
            }

            if (OnLogin != null)
            {
                bool ok = OnLogin.Invoke(username, password);
                if (ok)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblMsg.Text = "Login gagal. Periksa username/password.";
                }
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            var username = txtUser.Text.Trim();
            var password = txtPass.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMsg.Text = "Username dan password harus diisi.";
                return;
            }

            if (OnRegister != null)
            {
                bool ok = OnRegister.Invoke(username, password);
                if (ok)
                {
                    lblMsg.ForeColor = Color.Green;
                    lblMsg.Text = "Registrasi berhasil. Silakan login.";
                }
                else
                {
                    lblMsg.ForeColor = Color.Red;
                    lblMsg.Text = "Registrasi gagal (mungkin username sudah ada).";
                }
            }
        }
    }
}
