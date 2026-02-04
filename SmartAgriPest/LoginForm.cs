using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SmartAgriPest.DAL;

using SmartAgriPest.Helpers;
using SmartAgriPest.Models;


namespace SmartAgriPest
{
    public partial class LoginForm : Form
    {
        TextBox txtUsername;
        TextBox txtPassword;
        Button btnLogin;

        public LoginForm()
        {
            InitializeComponent();
            CreateUI();
        }

        private void CreateUI()
        {
            this.Text = "Login - SmartAgriPest";
            this.Width = 400;
            this.Height = 250;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblUser = new Label();
            lblUser.Text = "Username";
            lblUser.Left = 50;
            lblUser.Top = 40;

            txtUsername = new TextBox();
            txtUsername.Left = 150;
            txtUsername.Top = 35;
            txtUsername.Width = 150;

            Label lblPass = new Label();
            lblPass.Text = "Password";
            lblPass.Left = 50;
            lblPass.Top = 80;

            txtPassword = new TextBox();
            txtPassword.Left = 150;
            txtPassword.Top = 75;
            txtPassword.Width = 150;
            txtPassword.UseSystemPasswordChar = true;

            btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.Left = 150;
            btnLogin.Top = 120;
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var user = UserDAL.Login(
                txtUsername.Text.Trim(),
                txtPassword.Text.Trim()
            );

            if (user != null)
            {
                // 🔥 SET SESSION (QUAN TRỌNG NHẤT)
                UserSession.UserID = user.UserID;
                UserSession.Username = user.Username;
                UserSession.Role = user.RoleName;

                MessageBox.Show(
                    $"Đăng nhập thành công!\nUser: {user.Username}\nQuyền: {user.RoleName}"
                );

                MainForm frm = new MainForm(user.RoleName);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
            }
        }
    }
}
