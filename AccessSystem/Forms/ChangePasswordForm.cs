using AccessSystem.Helpers;
using AccessSystem.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace AccessSystem.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private readonly UserService _userService;

        public ChangePasswordForm()
        {
            InitializeComponent();
            _userService = Program.ServiceProvider.GetRequiredService<UserService>();
        }

        private async void BtnChange_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }
            if (newPass != confirm)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают.");
                return;
            }
            if (!ValidationHelper.IsPasswordComplex(newPass))
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов, буквы и цифры.");
                return;
            }

            bool result = await _userService.ChangePasswordAsync(SessionManager.CurrentUser.Id, oldPass, newPass, NetworkHelper.GetLocalIpAddress());
            if (result)
            {
                MessageBox.Show("Пароль успешно изменен.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный текущий пароль.");
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}