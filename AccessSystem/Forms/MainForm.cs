using System;
using System.Windows.Forms;
using AccessSystem.Services;

namespace AccessSystem.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadUserInfo();
            SetPermissions();
        }

        private void LoadUserInfo()
        {
            var user = SessionManager.CurrentUser;
            lblWelcome.Text = $"Добро пожаловать, {user?.FullName}";
            lblRole.Text = $"Роль: {SessionManager.CurrentUserRole}";
            lblLastLogin.Text = $"Последний вход: {user?.LastLogin?.ToString("dd.MM.yyyy HH:mm") ?? "неизвестно"}";
        }

        private void SetPermissions()
        {
            string role = SessionManager.CurrentUserRole;
            bool isAdmin = role == "Administrator";
            bool isManager = role == "Manager";
            bool isTeacherOrStudent = role == "Teacher" || role == "Student";
            bool isGuest = role == "Guest";

            btnUsers.Visible = isAdmin || isManager;
            btnLogs.Visible = isAdmin || isManager;
            btnSettings.Visible = isAdmin;
            btnChangePassword.Visible = !isGuest;
            btnBrowser.Visible = true;
            btnAbout.Visible = true;
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            var form = new UserManagementForm();
            form.ShowDialog();
        }

        private void BtnLogs_Click(object sender, EventArgs e)
        {
            var form = new LogsForm();
            form.ShowDialog();
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Настройки будут доступны в следующей версии.", "Информация");
        }

        private void BtnBrowser_Click(object sender, EventArgs e)
        {
            var form = new BrowserForm();
            form.ShowDialog();
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            var form = new ChangePasswordForm();
            form.ShowDialog();
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("СЦУД для образовательной платформы\nВерсия 1.0\n© 2025", "О программе");
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.CurrentUser = null;
            this.Close();
            Application.Restart();
        }
    }
}