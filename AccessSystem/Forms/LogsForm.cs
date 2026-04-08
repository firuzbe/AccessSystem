using AccessSystem.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AccessSystem.Forms
{
    public partial class LogsForm : Form
    {
        private readonly LogService _logService;

        public LogsForm()
        {
            InitializeComponent();
            _logService = Program.ServiceProvider.GetRequiredService<LogService>();
            cmbAction.SelectedIndex = 0;
            this.Load += async (s, e) => await LoadLogsAsync();
        }

        private async Task LoadLogsAsync()
        {
            DateTime? from = dtpFrom.Value.Date;
            DateTime? to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
            string username = string.IsNullOrEmpty(txtUsername.Text) ? null : txtUsername.Text;
            string action = cmbAction.SelectedItem.ToString() == "Все" ? null : cmbAction.SelectedItem.ToString();

            var logs = await _logService.GetLogsAsync(from, to, username, action);
            dgvLogs.DataSource = logs.Select(l => new
            {
                l.Id,
                Дата = l.Timestamp.ToString("dd.MM.yyyy HH:mm:ss"),
                Пользователь = l.Username,
                IP = l.IpAddress,
                Действие = l.Action,
                Детали = l.Details,
                Уровень = l.Level
            }).ToList();
            if (dgvLogs.Columns["Id"] != null)
                dgvLogs.Columns["Id"].Visible = false;
        }

        private async void BtnFilter_Click(object sender, EventArgs e) => await LoadLogsAsync();
        private async void BtnRefresh_Click(object sender, EventArgs e) => await LoadLogsAsync();
    }
}