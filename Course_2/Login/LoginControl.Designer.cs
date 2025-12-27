using System.Windows.Forms;

namespace ServiceCenter.Login
{
    partial class LoginControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lnkForgot;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Panel loginMain;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            loginMain = new Panel();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            lnkForgot = new LinkLabel();
            loginMain.SuspendLayout();
            SuspendLayout();
            // 
            // loginMain
            // 
            loginMain.BackColor = Color.Transparent;
            loginMain.Controls.Add(lblUser);
            loginMain.Controls.Add(txtUser);
            loginMain.Controls.Add(lblPass);
            loginMain.Controls.Add(txtPass);
            loginMain.Controls.Add(btnLogin);
            loginMain.Controls.Add(lnkForgot);
            loginMain.Dock = DockStyle.Fill;
            loginMain.Location = new Point(0, 0);
            loginMain.Name = "loginMain";
            loginMain.Padding = new Padding(30);
            loginMain.Size = new Size(430, 268);
            loginMain.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = SystemColors.ButtonHighlight;
            lblUser.Location = new Point(33, 30);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(80, 30);
            lblUser.TabIndex = 0;
            lblUser.Text = "Логин:";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUser
            // 
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(120, 30);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(220, 30);
            txtUser.TabIndex = 1;
            // 
            // lblPass
            // 
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPass.ForeColor = SystemColors.ButtonHighlight;
            lblPass.Location = new Point(33, 80);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(80, 30);
            lblPass.TabIndex = 2;
            lblPass.Text = "Пароль:";
            lblPass.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPass
            // 
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(120, 80);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(220, 30);
            txtPass.TabIndex = 3;
            txtPass.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.MediumSlateBlue;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(120, 137);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // lnkForgot
            // 
            lnkForgot.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lnkForgot.LinkColor = Color.White;
            lnkForgot.Location = new Point(120, 180);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(220, 30);
            lnkForgot.TabIndex = 5;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Забыли пароль?";
            lnkForgot.TextAlign = ContentAlignment.MiddleCenter;
            lnkForgot.LinkClicked += LnkForgot_LinkClicked;
            // 
            // LoginControl
            // 
            Controls.Add(loginMain);
            Name = "LoginControl";
            Size = new Size(430, 268);
            loginMain.ResumeLayout(false);
            loginMain.PerformLayout();
            ResumeLayout(false);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.Black, Color.Gray,
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            int radius = 15;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btnLogin.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btnLogin.Width - radius, btnLogin.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btnLogin.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            btnLogin.Region = new Region(path);
        }
    }
}
