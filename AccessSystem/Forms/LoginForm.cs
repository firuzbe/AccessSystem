using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using AccessSystem.Services;
using AccessSystem.Helpers;
using AccessSystem.Models;

namespace AccessSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private readonly LogService _logService;

        public LoginForm()
        {
            InitializeComponent();
            var services = Program.ServiceProvider;
            _authService = services.GetRequiredService<AuthService>();
            _logService = services.GetRequiredService<LogService>();
            LoadSavedLogin();
        }

        private void LoadSavedLogin()
        {
            // Простая реализация через Properties.Settings (добавьте при необходимости)
            // Сейчас пропустим для простоты
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string ip = NetworkHelper.GetLocalIpAddress();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            var (success, message, user) = await _authService.LoginAsync(username, password, ip);
            btnLogin.Enabled = true;

            if (success)
            {
                SessionManager.CurrentUser = user;
                // Сохранение настроек "Запомнить меня" – опционально
                this.Hide();
                var mainForm = new MainForm();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(message, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            pnlGuest.Visible = true;
            btnGuest.Enabled = false;
            txtGuestName.Focus();
        }

        private async void ConfirmGuestLogin()
        {
            string guestName = txtGuestName.Text.Trim();
            if (string.IsNullOrEmpty(guestName)) guestName = "Гость";
            string ip = NetworkHelper.GetLocalIpAddress();
            var guest = await _authService.CreateGuestAsync(guestName, ip);
            SessionManager.CurrentUser = guest;

            this.Hide();
            var mainForm = new MainForm();
            mainForm.ShowDialog();
            this.Close();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (pnlGuest.Visible)
                txtGuestName.Focus();
        }
    }
}