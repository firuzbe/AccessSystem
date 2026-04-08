using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using AccessSystem.Services;
using AccessSystem.Helpers;
using AccessSystem.Models;

namespace AccessSystem.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly UserService _userService;
        private List<User> _users;

        public UserManagementForm()
        {
            InitializeComponent();
            _userService = Program.ServiceProvider.GetRequiredService<UserService>();
            LoadUsers();
            cmbRoleFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
        }

        private async void LoadUsers()
        {
            _users = await _userService.GetAllUsersAsync();
            FilterUsers();
        }

        private void FilterUsers()
        {
            string search = txtSearch.Text.ToLower();
            string roleFilter = cmbRoleFilter.SelectedItem?.ToString() ?? "Все роли";
            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "Все";

            var filtered = _users.Where(u => !u.IsGuest).AsEnumerable();

            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(u => u.FullName.ToLower().Contains(search) || u.Username.ToLower().Contains(search));

            if (roleFilter != "Все роли")
                filtered = filtered.Where(u => u.Role?.Name == roleFilter);

            if (statusFilter == "Активен")
                filtered = filtered.Where(u => u.IsActive && !u.IsLocked);
            else if (statusFilter == "Заблокирован")
                filtered = filtered.Where(u => !u.IsActive || u.IsLocked);

            dgvUsers.DataSource = filtered.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Username,
                Роль = u.Role?.Name,
                Статус = u.IsActive && !u.IsLocked ? "Активен" : (u.IsLocked ? "Заблокирован" : "Неактивен"),
                u.LastLogin
            }).ToList();

            if (dgvUsers.Columns["Id"] != null)
                dgvUsers.Columns["Id"].Visible = false;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e) => FilterUsers();
        private void CmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e) => FilterUsers();
        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => FilterUsers();
        private void BtnRefresh_Click(object sender, EventArgs e) => LoadUsers();

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var dialog = new Form
            {
                Text = "Добавление пользователя",
                Size = new System.Drawing.Size(400, 350),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent
            };
            var txtFullName = new TextBox { Location = new System.Drawing.Point(120, 17), Width = 200 };
            var txtUsername = new TextBox { Location = new System.Drawing.Point(120, 57), Width = 200 };
            var txtPassword = new TextBox { Location = new System.Drawing.Point(120, 97), Width = 200, UseSystemPasswordChar = true };
            var txtConfirm = new TextBox { Location = new System.Drawing.Point(120, 137), Width = 200, UseSystemPasswordChar = true };
            var cmbRole = new ComboBox { Location = new System.Drawing.Point(120, 177), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Administrator", "Manager", "Teacher", "Student" });
            cmbRole.SelectedIndex = 3;
            var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(120, 230), Width = 80 };
            var btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(220, 230), Width = 80 };

            dialog.Controls.AddRange(new Control[] {
                new Label { Text = "ФИО:", Location = new System.Drawing.Point(20, 20), AutoSize = true }, txtFullName,
                new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 60), AutoSize = true }, txtUsername,
                new Label { Text = "Пароль:", Location = new System.Drawing.Point(20, 100), AutoSize = true }, txtPassword,
                new Label { Text = "Подтверждение:", Location = new System.Drawing.Point(20, 140), AutoSize = true }, txtConfirm,
                new Label { Text = "Роль:", Location = new System.Drawing.Point(20, 180), AutoSize = true }, cmbRole,
                btnOk, btnCancel
            });

            btnOk.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Заполните все поля и проверьте совпадение паролей.");
                    return;
                }
                if (!ValidationHelper.IsPasswordComplex(txtPassword.Text))
                {
                    MessageBox.Show("Пароль должен содержать минимум 8 символов, буквы и цифры.");
                    return;
                }
                int roleId = cmbRole.SelectedIndex + 1;
                bool success = await _userService.CreateUserAsync(txtFullName.Text, txtUsername.Text, txtPassword.Text, roleId, null,
                    SessionManager.CurrentUser?.Username ?? "Admin", NetworkHelper.GetLocalIpAddress());
                if (success)
                {
                    LoadUsers();
                    dialog.Close();
                }
                else
                {
                    MessageBox.Show("Пользователь с таким логином уже существует.");
                }
            };
            btnCancel.Click += (s, ev) => dialog.Close();
            dialog.ShowDialog();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            int userId = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;
            var user = _users.First(u => u.Id == userId);
            if (user.Role?.Name == "Administrator" && SessionManager.CurrentUserRole != "Administrator")
            {
                MessageBox.Show("Только администратор может редактировать администратора.");
                return;
            }
            var dialog = new Form
            {
                Text = "Редактирование пользователя",
                Size = new System.Drawing.Size(400, 300),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent
            };
            var txtFullName = new TextBox { Text = user.FullName, Location = new System.Drawing.Point(120, 17), Width = 200 };
            var cmbRole = new ComboBox { Location = new System.Drawing.Point(120, 57), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Administrator", "Manager", "Teacher", "Student" });
            cmbRole.SelectedItem = user.Role?.Name;
            var chkActive = new CheckBox { Text = "Активен", Location = new System.Drawing.Point(120, 100), Checked = user.IsActive };
            var btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(120, 150), Width = 80 };
            var btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(220, 150), Width = 80 };

            dialog.Controls.AddRange(new Control[] {
                new Label { Text = "ФИО:", Location = new System.Drawing.Point(20, 20), AutoSize = true }, txtFullName,
                new Label { Text = "Роль:", Location = new System.Drawing.Point(20, 60), AutoSize = true }, cmbRole,
                chkActive, btnSave, btnCancel
            });

            btnSave.Click += async (s, ev) =>
            {
                int roleId = cmbRole.SelectedIndex + 1;
                await _userService.UpdateUserAsync(user.Id, txtFullName.Text, roleId, chkActive.Checked,
                    SessionManager.CurrentUser.Username, NetworkHelper.GetLocalIpAddress());
                LoadUsers();
                dialog.Close();
            };
            btnCancel.Click += (s, ev) => dialog.Close();
            dialog.ShowDialog();
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            int userId = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;
            var user = _users.First(u => u.Id == userId);
            if (user.Role?.Name == "Administrator" && SessionManager.CurrentUserRole != "Administrator")
            {
                MessageBox.Show("Невозможно удалить администратора.");
                return;
            }
            if (MessageBox.Show($"Удалить пользователя {user.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _userService.DeleteUserAsync(userId, SessionManager.CurrentUser.Username, NetworkHelper.GetLocalIpAddress());
                LoadUsers();
            }
        }

        private async void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            int userId = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;
            string newPassword = "Temp1234";
            await _userService.ResetPasswordAsync(userId, newPassword, SessionManager.CurrentUser.Username, NetworkHelper.GetLocalIpAddress());
            MessageBox.Show($"Пароль сброшен на: {newPassword}");
        }
    }
}