namespace Course_2.Settings
{
    partial class ChangePasswordForm
    {
        private TextBox txtOld;
        private TextBox txtNew;
        private TextBox txtConfirm;
        private Label lblOld;
        private Label lblNew;
        private Label lblConfirm;
        private Button btnChange;

        private void InitializeComponent()
        {
            txtOld = new TextBox();
            txtNew = new TextBox();
            txtConfirm = new TextBox();
            lblOld = new Label();
            lblNew = new Label();
            lblConfirm = new Label();
            btnChange = new Button();
            SuspendLayout();
            // 
            // txtOld
            // 
            txtOld.Location = new Point(30, 40);
            txtOld.Name = "txtOld";
            txtOld.PasswordChar = '*';
            txtOld.Size = new Size(200, 27);
            txtOld.TabIndex = 1;
            // 
            // txtNew
            // 
            txtNew.Location = new Point(30, 100);
            txtNew.Name = "txtNew";
            txtNew.PasswordChar = '*';
            txtNew.Size = new Size(200, 27);
            txtNew.TabIndex = 3;
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(30, 160);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(200, 27);
            txtConfirm.TabIndex = 5;
            // 
            // lblOld
            // 
            lblOld.AutoSize = true;
            lblOld.BackColor = Color.LightGreen;
            lblOld.ForeColor = Color.Black;
            lblOld.Location = new Point(30, 20);
            lblOld.Name = "lblOld";
            lblOld.Size = new Size(116, 20);
            lblOld.TabIndex = 0;
            lblOld.Text = "Старый пароль";
            // 
            // lblNew
            // 
            lblNew.AutoSize = true;
            lblNew.BackColor = Color.LightGreen;
            lblNew.ForeColor = Color.Black;
            lblNew.Location = new Point(30, 80);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(112, 20);
            lblNew.TabIndex = 2;
            lblNew.Text = "Новый пароль";
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.BackColor = Color.LightGreen;
            lblConfirm.ForeColor = Color.Black;
            lblConfirm.Location = new Point(30, 140);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(121, 20);
            lblConfirm.TabIndex = 4;
            lblConfirm.Text = "Подтверждение";
            // 
            // btnChange
            // 
            btnChange.BackColor = Color.MediumSlateBlue;
            btnChange.FlatAppearance.BorderSize = 0;
            btnChange.FlatStyle = FlatStyle.Flat;
            btnChange.ForeColor = Color.White;
            btnChange.Location = new Point(30, 210);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(200, 40);
            btnChange.TabIndex = 6;
            btnChange.Text = "Изменить";
            btnChange.UseVisualStyleBackColor = false;
            btnChange.Click += btnChange_Click;
            btnChange.Paint += BtnChange_Paint;
            // 
            // ChangePasswordForm
            // 
            ClientSize = new Size(262, 273);
            Controls.Add(lblOld);
            Controls.Add(txtOld);
            Controls.Add(lblNew);
            Controls.Add(txtNew);
            Controls.Add(lblConfirm);
            Controls.Add(txtConfirm);
            Controls.Add(btnChange);
            Name = "ChangePasswordForm";
            Text = "Смена пароля";
            Load += ChangePasswordForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.LightGreen, Color.DarkGreen,
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void RoundButton(Button btn)
        {
            int radius = 15;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            btn.Region = new Region(path);
        }
        private void BtnChange_Paint(object sender, PaintEventArgs e)
        {
            RoundButton((Button)sender);
        }
    }

}