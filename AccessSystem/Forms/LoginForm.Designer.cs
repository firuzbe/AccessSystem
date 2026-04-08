namespace AccessSystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.CheckBox chkAutoLoginMoodle;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnGuest;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Panel pnlGuest;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.chkAutoLoginMoodle = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnGuest = new System.Windows.Forms.Button();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.pnlGuest = new System.Windows.Forms.Panel();
            this.pnlGuest.SuspendLayout();
            this.SuspendLayout();

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(50, 30);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(280, 23);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.PlaceholderText = "Логин";

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(50, 70);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(280, 23);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.PlaceholderText = "Пароль";
            this.txtPassword.UseSystemPasswordChar = true;

            // chkRememberMe
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.Location = new System.Drawing.Point(50, 105);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(110, 19);
            this.chkRememberMe.TabIndex = 2;
            this.chkRememberMe.Text = "Запомнить меня";
            this.chkRememberMe.UseVisualStyleBackColor = true;

            // chkAutoLoginMoodle
            this.chkAutoLoginMoodle.AutoSize = true;
            this.chkAutoLoginMoodle.Enabled = false;
            this.chkAutoLoginMoodle.Location = new System.Drawing.Point(50, 130);
            this.chkAutoLoginMoodle.Name = "chkAutoLoginMoodle";
            this.chkAutoLoginMoodle.Size = new System.Drawing.Size(184, 19);
            this.chkAutoLoginMoodle.TabIndex = 3;
            this.chkAutoLoginMoodle.Text = "Автовход в Moodle (неактивно)";
            this.chkAutoLoginMoodle.UseVisualStyleBackColor = true;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(50, 170);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(80, 30);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(140, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // btnGuest
            this.btnGuest.Location = new System.Drawing.Point(230, 170);
            this.btnGuest.Name = "btnGuest";
            this.btnGuest.Size = new System.Drawing.Size(120, 30);
            this.btnGuest.TabIndex = 6;
            this.btnGuest.Text = "Войти как гость";
            this.btnGuest.UseVisualStyleBackColor = true;
            this.btnGuest.Click += new System.EventHandler(this.BtnGuest_Click);

            // pnlGuest
            this.pnlGuest.Controls.Add(this.lblGuestName);
            this.pnlGuest.Controls.Add(this.txtGuestName);
            this.pnlGuest.Location = new System.Drawing.Point(50, 210);
            this.pnlGuest.Name = "pnlGuest";
            this.pnlGuest.Size = new System.Drawing.Size(300, 50);
            this.pnlGuest.TabIndex = 7;
            this.pnlGuest.Visible = false;

            // lblGuestName
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Location = new System.Drawing.Point(0, 5);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(79, 15);
            this.lblGuestName.TabIndex = 0;
            this.lblGuestName.Text = "Имя гостя:";

            // txtGuestName
            this.txtGuestName.Location = new System.Drawing.Point(85, 2);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(200, 23);
            this.txtGuestName.TabIndex = 1;
            this.txtGuestName.Text = "Гость";

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 311);
            this.Controls.Add(this.pnlGuest);
            this.Controls.Add(this.btnGuest);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.chkAutoLoginMoodle);
            this.Controls.Add(this.chkRememberMe);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Вход в систему СЦУД";
            this.pnlGuest.ResumeLayout(false);
            this.pnlGuest.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}